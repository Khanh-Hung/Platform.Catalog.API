using System.Text.Json;
using Platform.BuildingBlocks.DateTimes;
using Platform.Catalog.API.Infrastructure.Data;
using Platform.Messaging.Abstractions;
using Platform.Messaging.Configurations;
using Platform.Messaging.Helpers;
using Platform.Messaging.Models;

namespace Platform.Catalog.API.Consumers;

internal static class StockRetryProcessor
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private static readonly TimeSpan RetryClaimLeaseDuration = TimeSpan.FromMinutes(5);

    public static async Task<bool> ProcessDueRetryMessageAsync<TMessage>(
        IServiceScopeFactory scopeFactory,
        KafkaConsumerTopicRetryOptions consumerOptions,
        IKafkaMessagePublisher publisher,
        string messageType,
        Func<TMessage, CancellationToken, Task<KafkaMessageProcessResult>> processMessageAsync,
        Func<KafkaMessageContext<TMessage>, string, int, KafkaRetryEnvelope<TMessage>> createRetryEnvelope,
        Func<TMessage, bool> isPayloadValid,
        Func<TMessage, string?> keySelector,
        CancellationToken cancellationToken)
        where TMessage : class, new()
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
        return await KafkaPersistedRetryProcessor.ProcessDueRetryMessageAsync<TMessage, ClaimedKafkaRetryMessage>(
            token => ClaimDueRetryMessageAsync(dbContext, consumerOptions.GroupId, messageType, token),
            retryRecord => retryRecord.Id,
            retryRecord => retryRecord.Payload,
            (retryRecordId, token) => KafkaRetryStoreHelper.DeleteByIdAsync(
                dbContext,
                dbContext.StockConsumerRetryMessages,
                retryRecordId,
                token),
            (retryRecordId, updatedEnvelope, token) => KafkaRetryStoreHelper.UpdateEnvelopeByIdAsync(
                dbContext,
                dbContext.StockConsumerRetryMessages,
                retryRecordId,
                updatedEnvelope,
                JsonOptions,
                token),
            processMessageAsync,
            createRetryEnvelope,
            new KafkaPersistedRetryBehavior<TMessage>
            {
                IsPayloadValid = isPayloadValid,
                KeySelector = keySelector,
                CreateInvalidPersistedEnvelope = () =>
                {
                    var now = Clock.Now;
                    return KafkaEnvelopeFactory.CreateInvalidRetryEnvelope(
                        new TMessage(),
                        string.Empty,
                        "Invalid persisted retry payload.",
                        now,
                        now,
                        null,
                        null);
                }
            },
            publisher,
            consumerOptions,
            cancellationToken);
    }

    private static Task<ClaimedKafkaRetryMessage?> ClaimDueRetryMessageAsync(
        CatalogDbContext dbContext,
        string consumerGroup,
        string messageType,
        CancellationToken cancellationToken)
    {
        var now = Clock.Now;
        return KafkaRetryLeaseHelper.ClaimSingleAsync(
            dbContext,
            dbContext.StockConsumerRetryMessages
                .Where(x => !x.IsSoftDeleted
                    && x.ConsumerGroup == consumerGroup
                    && x.MessageType == messageType
                    && x.NextAttemptAt <= now)
                .OrderBy(x => x.NextAttemptAt)
                .ThenBy(x => x.CreatedAt),
            x => x.CreatedAt,
            (x, leaseUntil) => x.NextAttemptAt = leaseUntil,
            RetryClaimLeaseDuration,
            "StockConsumerRetryMessages",
            """
            AND candidate."ConsumerGroup" = @consumerGroup
            AND candidate."MessageType" = @messageType
            """,
            command =>
            {
                DbCommandParameterHelper.AddParameter(command, "@consumerGroup", consumerGroup);
                DbCommandParameterHelper.AddParameter(command, "@messageType", messageType);
            },
            cancellationToken);
    }
}
