using Application.Messaging;
using BuildingBlocks.Requests;
using BuildingBlocks.Responses;
using Catalog.API.Application.Features.Products.Responses;

namespace Catalog.API.Application.Features.Products.Queries.GetAll;

public sealed class GetAllProductsQuery : PagingRequest, IQuery<PagedResult<ProductResponse>>
{
    public GetAllProductsRequest Request { get; }
    public GetAllProductsQuery(GetAllProductsRequest request)
    {
        Request = request;
    }

}
