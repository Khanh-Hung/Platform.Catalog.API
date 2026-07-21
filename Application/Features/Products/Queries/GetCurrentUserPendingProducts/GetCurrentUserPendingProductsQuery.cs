using Application.Messaging;
using BuildingBlocks.Requests;
using BuildingBlocks.Responses;
using Catalog.API.Application.Features.Products.Responses;

namespace Catalog.API.Application.Features.Products.Queries.GetCurrentUserPendingProducts;

public sealed class GetCurrentUserPendingProductsQuery : PagingRequest, IQuery<PagedResult<ProductResponse>>
{
}
