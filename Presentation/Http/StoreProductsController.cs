using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BuildingBlocks.Requests;
using BuildingBlocks.Responses;
using Catalog.API.Application.Features.Products.Queries.GetProductsByStoreSlug;

namespace Catalog.API.Presentation.Http;

[Route("api/stores")]
[ApiController]
[Authorize]
public sealed class StoreProductsController : ControllerBase
{
    private readonly ISender _sender;

    public StoreProductsController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>
    /// Gets public products by store slug.
    /// </summary>
    [HttpGet("{slug}/products")]
    [AllowAnonymous]
    public async Task<IActionResult> GetProductsByStoreSlug(string slug, [FromQuery] PagingRequest request, CancellationToken cancellationToken)
    {
        var query = new GetProductsByStoreSlugQuery(slug)
        {
            Page = request.Page,
            PageSize = request.PageSize
        };

        var result = await _sender.Send(query, cancellationToken);
        return result.ToActionResult();
    }
}
