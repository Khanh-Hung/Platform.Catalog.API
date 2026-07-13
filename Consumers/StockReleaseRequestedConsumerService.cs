using System.Text.Json;
using Microsoft.Extensions.Options;
using Platform.BuildingBlocks.DateTimes;
using Platform.Catalog.API.Application.Features.Products.Services;
using Platform.Catalog.API.Infrastructure.Configurations;
using Platform.Catalog.API.Infrastructure.Data;
using Platform.Catalog.API.Infrastructure.Messaging;
using Platform.Catalog.API.Infrastructure.Persistence.Models;
using Platform.Contracts.Messages.Stocks;
using Platform.Messaging.Abstractions;
using Platform.Messaging.Helpers;
using Platform.Messaging.Hosting;
using Platform.Messaging.Models;

namespace Platform.Catalog.API.Consumers;

public sealed class StockReleaseRequestedConsumerService
    : KafkaJsonConsumerWithPersistentRetryBase<StockReleaseRequested, StockReleaseConsumerOptions>
{
    public StockReleaseRequestedConsumerService(
        IServiceScopeFactory scopeFactory,
        IOptions<StockReleaseConsumerOptions> consumerOptions,
        IKafkaConsumerFactory consumerFactory,
        IKafkaMessagePublisher publisher,
        ILogger<StockReleaseRequestedConsumerService> logger)
        : base(scopeFactory, consumerOptions, consumerFactory, publisher, logger)
    {
    }

    protected override string InvalidPayloadErrorMessage => "Invalid StockReleaseRequested payload.";

    protected override bool IsMessageValid(StockReleaseRequested message)
        => message.MessageId != Guid.Empty
            && message.OrderId != Guid.Empty
            && message.Items.Count > 0
            && message.Items.All(item => item.ProductId != Guid.Empty && item.Quantity > 0);

    protected override string? GetMessageKey(StockReleaseRequested message)
        => message.OrderId != Guid.Empty ? message.OrderId.ToString("N") : null;

    protected override DateTime GetOccurredAt(StockReleaseRequested message, DateTime failedAt)
        => message.OccurredAt == default ? failedAt : message.OccurredAt;

    protected override async Task<KafkaMessageProcessResult> ProcessMessageAsync(StockReleaseRequested message, CancellationToken cancellationToken)
    {
        using var scope = ScopeFactory.CreateScope();
        var reservationService = scope.ServiceProvider.GetRequiredService<StockReservationService>();
        var resultPublisher = scope.ServiceProvider.GetRequiredService<StockSagaResultPublisher>();

        try
        {
            await reservationService.ReleaseAsync(CreateOperationId(message.OrderId), message.Items, cancellationToken);
            await resultPublisher.PublishReleasedAsync(message.OrderId, message.Items, cancellationToken);
            return KafkaMessageProcessResult.Success();
        }
        catch (Exception ex)
        {
            return KafkaMessageProcessResult.Failure([ex.Message]);
        }
    }

    protected override async Task StoreRetryAsync(
        KafkaMessageContext<StockReleaseRequested> context,
        string error,
        int retryCount,
        CancellationToken cancellationToken)
    {
        using var scope = ScopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
        var retryEnvelope = CreateRetryEnvelope(context, error, retryCount);
        var payload = JsonSerializer.Serialize(retryEnvelope, SerializerOptions);
        var nextAttemptAt = retryEnvelope.NextAttemptAt ?? Clock.Now;

        await KafkaRetryStoreHelper.UpsertAsync(
            dbContext,
            dbContext.StockConsumerRetryMessages.Where(
                x => x.MessageId == context.Message.MessageId
                    && x.ConsumerGroup == ConsumerOptions.GroupId),
            () => new StockConsumerRetryMessageModel
            {
                MessageId = context.Message.MessageId,
                OrderId = context.Message.OrderId,
                ConsumerGroup = ConsumerOptions.GroupId,
                MessageType = nameof(StockReleaseRequested),
                Payload = payload,
                RetryCount = retryEnvelope.RetryCount,
                NextAttemptAt = nextAttemptAt
            },
            existingRetry =>
            {
                existingRetry.Payload = payload;
                existingRetry.RetryCount = retryEnvelope.RetryCount;
                existingRetry.NextAttemptAt = nextAttemptAt;
            },
            cancellationToken);
    }

    protected override Task<bool> ProcessDueRetryMessageAsync(CancellationToken cancellationToken)
        => StockRetryProcessor.ProcessDueRetryMessageAsync(
            ScopeFactory,
            ConsumerOptions,
            Publisher,
            nameof(StockReleaseRequested),
            (StockReleaseRequested message, CancellationToken token) => ProcessMessageAsync(message, token),
            (KafkaMessageContext<StockReleaseRequested> context, string error, int retryCount) => CreateRetryEnvelope(context, error, retryCount),
            message => message.MessageId != Guid.Empty
                && message.OrderId != Guid.Empty
                && message.Items.Count > 0
                && message.Items.All(item => item.ProductId != Guid.Empty && item.Quantity > 0),
            message => message.OrderId != Guid.Empty ? message.OrderId.ToString("N") : null,
            cancellationToken);

    private static string CreateOperationId(Guid orderId) => $"stock-release:{orderId:N}";
}
