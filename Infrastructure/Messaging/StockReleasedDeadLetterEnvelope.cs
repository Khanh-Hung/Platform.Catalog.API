using Contracts.Messages.Stocks;
using Messaging.Models;

namespace Catalog.API.Infrastructure.Messaging;

public sealed class StockReleasedDeadLetterEnvelope : KafkaDeadLetterEnvelope<StockReleased>
{
}
