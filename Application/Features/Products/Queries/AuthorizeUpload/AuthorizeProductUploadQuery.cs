using Application.Messaging;
using Catalog.API.Application.Features.Products.Responses;

namespace Catalog.API.Application.Features.Products.Queries.AuthorizeUpload;

public sealed record AuthorizeProductUploadQuery(Guid ProductId) : IQuery<ProductUploadAuthorizationResponse>;
