using Application.Messaging;
using BuildingBlocks.Requests;
using BuildingBlocks.Responses;
using Catalog.API.Application.Features.Products.Responses;

namespace Catalog.API.Application.Features.Products.Queries.GetProductsByStoreSlug;

public sealed class GetProductsByStoreSlugQuery : PagingRequest, IQuery<PagedResult<ProductResponse>>
{
    public string Slug { get; }

    public GetProductsByStoreSlugQuery(string slug)
    {
        Slug = slug;
    }
}
