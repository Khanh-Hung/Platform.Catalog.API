using Platform.BuildingBlocks.DateTimes;
using Platform.Catalog.API.Application.Abstractions.Messaging;
using Platform.Contracts.Messages.Stocks;

namespace Platform.Catalog.API.Infrastructure.Messaging;

public sealed class StockSagaResultPublisher
{
    private readonly ICatalogOutboxWriter _outboxWriter;

    public StockSagaResultPublisher(ICatalogOutboxWriter outboxWriter)
    {
        _outboxWriter = outboxWriter;
    }

    public Task PublishReservedAsync(Guid orderId, IReadOnlyCollection<StockAdjustmentItemMessage> items, CancellationToken cancellationToken)
        => _outboxWriter.EnqueueAsync(
            new StockReserved
            {
                MessageId = Guid.CreateVersion7(),
                OrderId = orderId,
                OccurredAt = Clock.Now,
                Items = items.ToList()
            },
            cancellationToken);

    public Task PublishReservationFailedAsync(Guid orderId, string reason, IReadOnlyCollection<StockAdjustmentItemMessage> items, CancellationToken cancellationToken)
        => _outboxWriter.EnqueueAsync(
            new StockReservationFailed
            {
                MessageId = Guid.CreateVersion7(),
                OrderId = orderId,
                OccurredAt = Clock.Now,
                Reason = reason,
                Items = items.ToList()
            },
            cancellationToken);

    public Task PublishReleasedAsync(Guid orderId, IReadOnlyCollection<StockAdjustmentItemMessage> items, CancellationToken cancellationToken)
        => _outboxWriter.EnqueueAsync(
            new StockReleased
            {
                MessageId = Guid.CreateVersion7(),
                OrderId = orderId,
                OccurredAt = Clock.Now,
                Items = items.ToList()
            },
            cancellationToken);
}
