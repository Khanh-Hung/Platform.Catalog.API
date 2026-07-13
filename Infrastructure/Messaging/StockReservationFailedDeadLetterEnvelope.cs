using Platform.Contracts.Messages.Stocks;
using Platform.Messaging.Models;

namespace Platform.Catalog.API.Infrastructure.Messaging;

public sealed class StockReservationFailedDeadLetterEnvelope : KafkaDeadLetterEnvelope<StockReservationFailed>
{
}
