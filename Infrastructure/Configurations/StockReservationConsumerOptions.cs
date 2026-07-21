using Messaging.Configurations;

namespace Catalog.API.Infrastructure.Configurations;

public sealed class StockReservationConsumerOptions : KafkaConsumerTopicRetryOptions
{
    public bool Enabled { get; set; }
}
