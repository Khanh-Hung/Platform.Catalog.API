namespace Platform.Catalog.API.Infrastructure.Constants;

public static class ConfigurationValidationMessages
{
    public const string StockReservationTopicRequired = "Messaging:StockReservation:Topic is required.";
    public const string StockReservationDeadLetterTopicRequired = "Messaging:StockReservation:DeadLetterTopic is required.";
    public const string StockReservationGroupIdRequired = "Messaging:StockReservation:GroupId is required.";
    public const string StockReservationMaxRetryCountInvalid = "Messaging:StockReservation:MaxRetryCount must be greater than zero.";
    public const string StockReservationBaseRetryDelayInvalid = "Messaging:StockReservation:BaseRetryDelaySeconds must be greater than zero.";
    public const string StockReservationMaxRetryDelayInvalid = "Messaging:StockReservation:MaxRetryDelaySeconds must be greater than zero.";
    public const string StockReservationRetryDelayRangeInvalid = "Messaging:StockReservation:MaxRetryDelaySeconds must be greater than or equal to BaseRetryDelaySeconds.";
    public const string StockReleaseTopicRequired = "Messaging:StockRelease:Topic is required.";
    public const string StockReleaseDeadLetterTopicRequired = "Messaging:StockRelease:DeadLetterTopic is required.";
    public const string StockReleaseGroupIdRequired = "Messaging:StockRelease:GroupId is required.";
    public const string StockReleaseMaxRetryCountInvalid = "Messaging:StockRelease:MaxRetryCount must be greater than zero.";
    public const string StockReleaseBaseRetryDelayInvalid = "Messaging:StockRelease:BaseRetryDelaySeconds must be greater than zero.";
    public const string StockReleaseMaxRetryDelayInvalid = "Messaging:StockRelease:MaxRetryDelaySeconds must be greater than zero.";
    public const string StockReleaseRetryDelayRangeInvalid = "Messaging:StockRelease:MaxRetryDelaySeconds must be greater than or equal to BaseRetryDelaySeconds.";
    public const string StockReservedTopicRequired = "Messaging:StockReserved:Topic is required.";
    public const string StockReservedDeadLetterTopicRequired = "Messaging:StockReserved:DeadLetterTopic is required.";
    public const string StockReservedMaxRetryCountInvalid = "Messaging:StockReserved:MaxRetryCount must be greater than zero.";
    public const string StockReservationFailedTopicRequired = "Messaging:StockReservationFailed:Topic is required.";
    public const string StockReservationFailedDeadLetterTopicRequired = "Messaging:StockReservationFailed:DeadLetterTopic is required.";
    public const string StockReservationFailedMaxRetryCountInvalid = "Messaging:StockReservationFailed:MaxRetryCount must be greater than zero.";
    public const string StockReleasedTopicRequired = "Messaging:StockReleased:Topic is required.";
    public const string StockReleasedDeadLetterTopicRequired = "Messaging:StockReleased:DeadLetterTopic is required.";
    public const string StockReleasedMaxRetryCountInvalid = "Messaging:StockReleased:MaxRetryCount must be greater than zero.";
    public const string OutboxDispatchIntervalInvalid = "OutboxProcessing:DispatchIntervalSeconds must be greater than zero.";
    public const string OutboxBaseRetryDelayInvalid = "OutboxProcessing:BaseRetryDelaySeconds must be greater than zero.";
    public const string OutboxMaxRetryDelayInvalid = "OutboxProcessing:MaxRetryDelaySeconds must be greater than zero.";
    public const string OutboxRetryDelayRangeInvalid = "OutboxProcessing:MaxRetryDelaySeconds must be greater than or equal to BaseRetryDelaySeconds.";
    public const string OutboxCleanupIntervalInvalid = "OutboxProcessing:CleanupIntervalMinutes must be greater than zero.";
    public const string OutboxProcessedRetentionInvalid = "OutboxProcessing:ProcessedRetentionDays must be greater than zero.";
    public const string OutboxCleanupBatchSizeInvalid = "OutboxProcessing:CleanupBatchSize must be greater than zero.";
}
