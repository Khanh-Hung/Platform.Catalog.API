using Contracts.Messages.Stocks;
using Messaging.Models;

namespace Catalog.API.Infrastructure.Messaging;

public sealed class StockReservedDeadLetterEnvelope : KafkaDeadLetterEnvelope<StockReserved>
{
}
