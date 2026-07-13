using Platform.Messaging.Configurations;

namespace Platform.Catalog.API.Infrastructure.Configurations;

public sealed class StockReservationConsumerOptions : KafkaConsumerTopicRetryOptions
{
    public bool Enabled { get; set; }
}
