using Application.Messaging;
using Catalog.API.Application.Features.Categories.Responses;

namespace Catalog.API.Application.Features.Categories.Commands.Create;

public sealed class CreateCategoryCommand : ICommand<CategoryResponse>
{
    public CreateCategoryCommand(CreateCategoryRequest request)
    {
        Request = request;
    }

    public CreateCategoryRequest Request { get; }
}
