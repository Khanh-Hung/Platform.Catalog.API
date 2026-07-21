using Application.Messaging;
using BuildingBlocks.Requests;
using BuildingBlocks.Responses;
using Catalog.API.Application.Features.Products.Responses;

namespace Catalog.API.Application.Features.Products.Queries.GetPendingOwnerApprovalProducts;

public sealed class GetPendingOwnerApprovalProductsQuery : PagingRequest, IQuery<PagedResult<ProductResponse>>
{
}
