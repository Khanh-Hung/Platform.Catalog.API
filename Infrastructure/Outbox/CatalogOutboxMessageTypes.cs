namespace Platform.Catalog.API.Infrastructure.Outbox;

public static class CatalogOutboxMessageTypes
{
    public const string StockReserved = "stock.reserved";
    public const string StockReservationFailed = "stock.reservation-failed";
    public const string StockReleased = "stock.released";
}
