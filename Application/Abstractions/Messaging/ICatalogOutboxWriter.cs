using Platform.Contracts.Messages.Stocks;

namespace Platform.Catalog.API.Application.Abstractions.Messaging;

public interface ICatalogOutboxWriter
{
    Task EnqueueAsync(StockReserved message, CancellationToken cancellationToken = default);
    Task EnqueueAsync(StockReservationFailed message, CancellationToken cancellationToken = default);
    Task EnqueueAsync(StockReleased message, CancellationToken cancellationToken = default);
}
