using Application.Abstractions.Data;
using Application.Abstractions.Storage;
using Application.Messaging;
using BuildingBlocks.Responses;
using Catalog.API.Application.Features.ProductCoverImages.Responses;
using Catalog.API.Application.Features.ProductCoverImages.Shared;
using Catalog.API.Application.Features.Products.Mappers;
using Catalog.API.Application.Features.Products.Responses;
using Catalog.API.Domain.Enums;
using Catalog.API.Infrastructure.Persistence.Models;

namespace Catalog.API.Application.Features.Products.Queries.GetById;

public sealed class GetProductByIdHandler : IQueryHandler<GetProductByIdQuery, ProductResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBlobService _blobService;

    public GetProductByIdHandler(IUnitOfWork unitOfWork, IBlobService blobService)
    {
        _unitOfWork = unitOfWork;
        _blobService = blobService;
    }

    public async Task<Result<ProductResponse>> Handle(GetProductByIdQuery query, CancellationToken cancellationToken)
    {
        var product = await _unitOfWork
            .GetRepository<ProductModel>()
            .FindAsync(
                x => x.Id == query.ProductId && x.Status == ProductStatus.Active,
                true,
                cancellationToken,
                x => x.Category,
                x => x.CoverImage!);

        if (product is null)
        {
            return Result<ProductResponse>.Failure(StatusCodes.Status404NotFound, "Product not found.");
        }

        return Result<ProductResponse>.Success(product.ToResponse(product.ResolveCoverImageUrl(_blobService)));
    }
}
