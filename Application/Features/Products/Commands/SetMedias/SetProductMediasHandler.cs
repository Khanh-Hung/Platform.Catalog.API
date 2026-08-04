using Application.Abstractions.Data;
using Application.Messaging;
using BuildingBlocks.Responses;
using Catalog.API.Application.Features.Products.Mappers;
using Catalog.API.Domain.Entities;
using Catalog.API.Domain.Enums;
using Catalog.API.Infrastructure.Persistence.Models;
using SystemContext.Abstractions;

namespace Catalog.API.Application.Features.Products.Commands.SetMedias;

public sealed class SetProductMediasHandler : ICommandHandler<SetProductMediasCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserContext _userContext;

    public SetProductMediasHandler(IUnitOfWork unitOfWork, IUserContext userContext)
    {
        _unitOfWork = unitOfWork;
        _userContext = userContext;
    }

    public async Task<Result<bool>> Handle(SetProductMediasCommand command, CancellationToken cancellationToken)
    {
        if (_userContext.UserId is null)
            return Result<bool>.Failure(StatusCodes.Status401Unauthorized, "Unauthorized.");

        var userId = _userContext.UserId.Value;

        var productModel = await _unitOfWork
            .GetRepository<ProductModel>()
            .FindAsync(
                x => x.Id == command.ProductId,
                false,
                cancellationToken,
                x => x.Category,
                x => x.MediaFiles,
                x => x.CoverImage!);

        if (productModel is null || productModel.Status == ProductStatus.Deleted)
            return Result<bool>.Failure(StatusCodes.Status404NotFound, "Product not found.");

        if (productModel.Status == ProductStatus.Active)
            return Result<bool>.Failure(StatusCodes.Status400BadRequest, "Active product medias cannot be updated.");

        if (!Guid.TryParse(productModel.CreatedBy, out var ownerId) || ownerId != userId)
            return Result<bool>.Failure(StatusCodes.Status403Forbidden, "You do not own this product.");

        var product = productModel.ToDomain();
        var newMediaEntities = new List<ProductMedia>();
        var sortOrder = 0;

        foreach (var item in command.Request.Items)
        {
            newMediaEntities.Add(new ProductMedia(
                command.ProductId,
                item.BlobName,
                item.ContainerName,
                item.FileName,
                item.ContentType,
                item.Size,
                MediaType.Image,
                sortOrder++,
                item.AltText));
        }

        product.SetMediaFiles(newMediaEntities);

        foreach (var oldMedia in productModel.MediaFiles.ToList())
        {
            _unitOfWork.GetRepository<ProductMediaModel>().Remove(oldMedia);
        }

        foreach (var media in product.MediaFiles)
        {
            await _unitOfWork.GetRepository<ProductMediaModel>().AddAsync(media.ToPersistence(), cancellationToken);
        }

        await SyncCoverFromPrimaryMediaAsync(product, productModel, command.Request.Items, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }

    private async Task SyncCoverFromPrimaryMediaAsync(
        Product product,
        ProductModel productModel,
        IReadOnlyCollection<SetProductMediaItemRequest> requestItems,
        CancellationToken cancellationToken)
    {
        var requestedPrimaryIndex = requestItems
            .Select((item, index) => new { item.IsPrimary, Index = index })
            .FirstOrDefault(x => x.IsPrimary)
            ?.Index;

        var primaryMedia = requestedPrimaryIndex.HasValue
            ? product.MediaFiles.ElementAtOrDefault(requestedPrimaryIndex.Value)
            : product.MediaFiles.OrderBy(x => x.SortOrder).FirstOrDefault();

        if (primaryMedia is null)
            return;

        if (product.CoverImage is null)
        {
            var coverImage = new ProductCoverImage(
                product.Id,
                primaryMedia.BlobName,
                primaryMedia.ContainerName,
                primaryMedia.FileName,
                primaryMedia.ContentType,
                primaryMedia.Size,
                primaryMedia.AltText);

            product.SetCoverImage(coverImage);
            productModel.CoverImage = coverImage.ToPersistence();
            await _unitOfWork.GetRepository<ProductCoverImageModel>().AddAsync(productModel.CoverImage, cancellationToken);
            return;
        }

        product.CoverImage.UpdateMetadata(
            primaryMedia.BlobName,
            primaryMedia.ContainerName,
            primaryMedia.FileName,
            primaryMedia.ContentType,
            primaryMedia.Size,
            primaryMedia.AltText);

        product.SetCoverImage(product.CoverImage);
        productModel.CoverImage!.ApplyDomainState(product.CoverImage);
        _unitOfWork.GetRepository<ProductCoverImageModel>().Update(productModel.CoverImage!);
    }
}
