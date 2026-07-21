using Catalog.API.Domain.Enums;
using Catalog.API.Infrastructure.Persistence.Models;
using Catalog.Grpc;
using Common.Grpc;

namespace Catalog.API.Presentation.Grpc;

public static class CatalogIntegrationMapper
{
    public static GetProductCartSnapshotResponse ToSuccessResponse(this ProductModel product)
    {
        // Chỉ trả các field Ordering cần để kiểm tra rule của cart.
        return new GetProductCartSnapshotResponse
        {
            Status = ResponseStatusExtensions.Success(),
            Data = new ProductCartSnapshotData
            {
                Id = product.Id.ToString(),
                Title = product.Title,
                Price = product.Price,
                IsActive = product.Status == ProductStatus.Active,
                Stock = product.Stock
            }
        };
    }

}
