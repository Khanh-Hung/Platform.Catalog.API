using Catalog.API.Application.Features.Categories.Responses;
using Catalog.API.Domain.Entities;
using Catalog.API.Infrastructure.Persistence.Models;

namespace Catalog.API.Application.Features.Categories.Mappers;

public static class CategoryResponseMapper
{
    public static CategoryResponse ToResponse(this CategoryModel category)
    {
        return new CategoryResponse
        {
            Id = category.Id,
            Name = category.Name,
            Status = category.Status
        };
    }

    public static CategoryResponse ToResponse(this Category category)
    {
        return new CategoryResponse
        {
            Id = category.Id,
            Name = category.Name,
            Status = category.Status
        };
    }
}
