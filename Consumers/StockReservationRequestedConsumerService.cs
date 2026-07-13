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

public sealed class StockReservationRequestedConsumerService
    : KafkaJsonConsumerWithPersistentRetryBase<StockReservationRequested, StockReservationConsumerOptions>
{
    public StockReservationRequestedConsumerService(
        IServiceScopeFactory scopeFactory,
        IOptions<StockReservationConsumerOptions> consumerOptions,
        IKafkaConsumerFactory consumerFactory,
        IKafkaMessagePublisher publisher,
        ILogger<StockReservationRequestedConsumerService> logger)
        : base(scopeFactory, consumerOptions, consumerFactory, publisher, logger)
    {
    }

    protected override string InvalidPayloadErrorMessage => "Invalid StockReservationRequested payload.";

    protected override bool IsMessageValid(StockReservationRequested message)
        => message.MessageId != Guid.Empty
            && message.OrderId != Guid.Empty
            && message.Items.Count > 0
            && message.Items.All(item => item.ProductId != Guid.Empty && item.Quantity > 0);

    protected override string? GetMessageKey(StockReservationRequested message)
        => message.OrderId != Guid.Empty ? message.OrderId.ToString("N") : null;

    protected override DateTime GetOccurredAt(StockReservationRequested message, DateTime failedAt)
        => message.OccurredAt == default ? failedAt : message.OccurredAt;

    protected override async Task<KafkaMessageProcessResult> ProcessMessageAsync(StockReservationRequested message, CancellationToken cancellationToken)
    {
        using var scope = ScopeFactory.CreateScope();
        var reservationService = scope.ServiceProvider.GetRequiredService<StockReservationService>();
        var resultPublisher = scope.ServiceProvider.GetRequiredService<StockSagaResultPublisher>();

        try
        {
            await reservationService.ReserveAsync(
                CreateOperationId(message.OrderId),
                message.Items,
                cancellationToken);
            await resultPublisher.PublishReservedAsync(message.OrderId, message.Items, cancellationToken);
            return KafkaMessageProcessResult.Success();
        }
        catch (InvalidOperationException ex)
        {
            await resultPublisher.PublishReservationFailedAsync(message.OrderId, ex.Message, message.Items, cancellationToken);
            return KafkaMessageProcessResult.Success();
        }
    }

    protected override async Task StoreRetryAsync(
        KafkaMessageContext<StockReservationRequested> context,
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
                MessageType = nameof(StockReservationRequested),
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
            nameof(StockReservationRequested),
            (StockReservationRequested message, CancellationToken token) => ProcessMessageAsync(message, token),
            (KafkaMessageContext<StockReservationRequested> context, string error, int retryCount) => CreateRetryEnvelope(context, error, retryCount),
            message => message.MessageId != Guid.Empty
                && message.OrderId != Guid.Empty
                && message.Items.Count > 0
                && message.Items.All(item => item.ProductId != Guid.Empty && item.Quantity > 0),
            message => message.OrderId != Guid.Empty ? message.OrderId.ToString("N") : null,
            cancellationToken);

    private static string CreateOperationId(Guid orderId) => $"stock-reservation:{orderId:N}";
}
