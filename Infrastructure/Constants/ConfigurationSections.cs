namespace Platform.Catalog.API.Infrastructure.Constants;

public static class ConfigurationSections
{
    public const string StockReservationMessaging = "Messaging:StockReservation";
    public const string StockReleaseMessaging = "Messaging:StockRelease";
    public const string StockReservedMessaging = "Messaging:StockReserved";
    public const string StockReservationFailedMessaging = "Messaging:StockReservationFailed";
    public const string StockReleasedMessaging = "Messaging:StockReleased";
    public const string OutboxProcessing = "OutboxProcessing";
}
