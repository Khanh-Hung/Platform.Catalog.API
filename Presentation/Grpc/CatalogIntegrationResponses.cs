using Common.Grpc;
using Catalog.Grpc;

namespace Catalog.API.Presentation.Grpc;

public static class CatalogIntegrationResponses
{
    public static GetProductCartSnapshotResponse Failure(string errorMessage)
        => new()
        {
            Status = ResponseStatusExtensions.Failure(errorMessage)
        };

    public static AdjustStockResponse FailureAdjustStock(string errorMessage)
        => new()
        {
            Status = ResponseStatusExtensions.Failure(errorMessage)
        };

    public static AdjustStockResponse SuccessAdjustStock()
        => new()
        {
            Status = ResponseStatusExtensions.Success()
        };

}
