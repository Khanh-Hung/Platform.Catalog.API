using Application.Messaging;
using BuildingBlocks.Requests;
using BuildingBlocks.Responses;
using Catalog.API.Application.Features.ProductMedias.Responses;

namespace Catalog.API.Application.Features.ProductMedias.Queries.GetAll;

public sealed class GetAllProductMediasQuery : PagingRequest, IQuery<PagedResult<ProductMediaResponse>>
{
    public GetAllProductMediasRequest Request { get; }
    public GetAllProductMediasQuery(GetAllProductMediasRequest request)
    {
        Request = request;
    }

}
