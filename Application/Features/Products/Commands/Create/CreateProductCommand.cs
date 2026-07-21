using Application.Messaging;
using Catalog.API.Application.Features.Products.Responses;

namespace Catalog.API.Application.Features.Products.Commands.Create;

public sealed class CreateProductCommand : ICommand<ProductResponse>
{
    public CreateProductRequest Request { get; }

    public CreateProductCommand(CreateProductRequest request)
    {
        Request = request;
    }
}
