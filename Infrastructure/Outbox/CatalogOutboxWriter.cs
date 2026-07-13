using System.Text.Json;
using Platform.Application.Abstractions.Data;
using Platform.Catalog.API.Application.Abstractions.Messaging;
using Platform.Catalog.API.Infrastructure.Persistence.Models;
using Platform.Contracts.Messages.Stocks;

namespace Platform.Catalog.API.Infrastructure.Outbox;

public sealed class CatalogOutboxWriter : ICatalogOutboxWriter
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly IUnitOfWork _unitOfWork;

    public CatalogOutboxWriter(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public Task EnqueueAsync(StockReserved message, CancellationToken cancellationToken = default)
        => EnqueueAsync(CatalogOutboxMessageTypes.StockReserved, message, cancellationToken);

    public Task EnqueueAsync(StockReservationFailed message, CancellationToken cancellationToken = default)
        => EnqueueAsync(CatalogOutboxMessageTypes.StockReservationFailed, message, cancellationToken);

    public Task EnqueueAsync(StockReleased message, CancellationToken cancellationToken = default)
        => EnqueueAsync(CatalogOutboxMessageTypes.StockReleased, message, cancellationToken);

    private async Task EnqueueAsync<TMessage>(string messageType, TMessage message, CancellationToken cancellationToken)
    {
        var outboxMessage = new OutboxMessageModel
        {
            MessageType = messageType,
            Payload = JsonSerializer.Serialize(message, JsonOptions)
        };

        await _unitOfWork.GetRepository<OutboxMessageModel>().AddAsync(outboxMessage, cancellationToken);
    }
}
