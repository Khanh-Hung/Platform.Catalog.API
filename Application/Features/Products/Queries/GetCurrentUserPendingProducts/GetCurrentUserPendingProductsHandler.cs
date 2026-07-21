using Application.Abstractions.Data;
using Application.Abstractions.Storage;
using Application.Messaging;
using BuildingBlocks.Abstractions;
using BuildingBlocks.Responses;
using Catalog.API.Application.Features.ProductCoverImages.Responses;
using Catalog.API.Application.Features.ProductCoverImages.Shared;
using Catalog.API.Application.Features.Products.Mappers;
using Catalog.API.Application.Features.Products.Responses;
using Catalog.API.Domain.Enums;
using Catalog.API.Infrastructure.Persistence.Models;

namespace Catalog.API.Application.Features.Products.Queries.GetCurrentUserPendingProducts;

public sealed class GetCurrentUserPendingProductsHandler : IQueryHandler<GetCurrentUserPendingProductsQuery, PagedResult<ProductResponse>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserProvider _currentUserProvider;
    private readonly IBlobService _blobService;

    public GetCurrentUserPendingProductsHandler(IUnitOfWork unitOfWork, ICurrentUserProvider currentUserProvider, IBlobService blobService)
    {
        _unitOfWork = unitOfWork;
        _currentUserProvider = currentUserProvider;
        _blobService = blobService;
    }

    public async Task<Result<PagedResult<ProductResponse>>> Handle(GetCurrentUserPendingProductsQuery query, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(_currentUserProvider.CurrentUserId, out var currentUserId))
            return Result<PagedResult<ProductResponse>>.Failure(StatusCodes.Status401Unauthorized, "Current user is invalid.");

        var userId = currentUserId.ToString();

        var products = await _unitOfWork
            .GetRepository<ProductModel>()
            .GetPagedAsync(
                query.Page,
                query.PageSize,
                x => x.CreatedBy == userId
                    && (x.Status == ProductStatus.Draft
                        || x.Status == ProductStatus.PendingOwnerReview),
                x => x.CreatedAt,
                true,
                cancellationToken,
                x => x.Category,
                x => x.CoverImage!);

        var items = products.Items
            .Select(x => x.ToResponse(x.ResolveCoverImageUrl(_blobService)))
            .ToList();

        var pagedResult = new PagedResult<ProductResponse>
        {
            Items = items,
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = products.TotalCount
        };

        return Result<PagedResult<ProductResponse>>.Success(pagedResult);
    }
}
