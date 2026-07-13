using Platform.Domain.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace Platform.Catalog.API.Infrastructure.Persistence.Models;

[Table("StockConsumerRetryMessages")]
public sealed class StockConsumerRetryMessageModel : Entity
{
    public Guid? MessageId { get; set; }
    public Guid? OrderId { get; set; }
    public string ConsumerGroup { get; set; } = string.Empty;
    public string MessageType { get; set; } = string.Empty;
    public string Payload { get; set; } = string.Empty;
    public int RetryCount { get; set; }
    public DateTime NextAttemptAt { get; set; }
}
