using Catalog.API.Domain.Enums;

namespace Catalog.API.Application.Features.Categories.Responses;

public sealed class CategoryResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = null!;
    public CategoryStatus Status { get; init; }
}
