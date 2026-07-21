using Application.Messaging;
using Catalog.API.Application.Features.Products.Responses;

namespace Catalog.API.Application.Features.Products.Queries.GetById;

public sealed record GetProductByIdQuery(Guid ProductId) : IQuery<ProductResponse>;
