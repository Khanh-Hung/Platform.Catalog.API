namespace Catalog.API.Application.Features.Categories.Commands.Create;

public sealed class CreateCategoryRequest
{
    public string Name { get; init; } = null!;
}
