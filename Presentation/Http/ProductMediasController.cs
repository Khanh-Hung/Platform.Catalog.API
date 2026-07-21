using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BuildingBlocks.Requests;
using BuildingBlocks.Responses;
using Catalog.API.Application.Features.ProductMedias.Queries.GetAll;

namespace Catalog.API.Presentation.Http;

[Route("api/product-medias")]
[ApiController]
[Authorize]
public sealed class ProductMediasController : ControllerBase
{
    private readonly ISender _sender;

    public ProductMediasController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>
    /// Gets public product medias with paging.
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll(
        [FromQuery] GetAllProductMediasRequest request,
        [FromQuery] PagingRequest pageRequest,
        CancellationToken cancellationToken)
    {
        var query = new GetAllProductMediasQuery(request)
        {
            Page = pageRequest.Page,
            PageSize = pageRequest.PageSize
        };

        var result = await _sender.Send(query, cancellationToken);
        return result.ToActionResult();
    }
}
