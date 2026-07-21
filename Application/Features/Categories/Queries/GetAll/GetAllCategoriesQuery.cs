using Application.Messaging;
using BuildingBlocks.Requests;
using BuildingBlocks.Responses;
using Catalog.API.Application.Features.Categories.Responses;

namespace Catalog.API.Application.Features.Categories.Queries.GetAll;

public sealed class GetAllCategoriesQuery : PagingRequest, IQuery<PagedResult<CategoryResponse>>
{
}
