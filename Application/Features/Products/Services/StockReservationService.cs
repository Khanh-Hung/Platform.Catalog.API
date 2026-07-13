using Platform.Application.Abstractions.Data;
using Platform.Catalog.API.Application.Features.Products.Mappers;
using Platform.Catalog.API.Domain.Enums;
using Platform.Catalog.API.Infrastructure.Persistence.Models;
using Platform.Contracts.Messages.Stocks;

namespace Platform.Catalog.API.Application.Features.Products.Services;

public sealed class StockReservationService
{
    private readonly IUnitOfWork _unitOfWork;

    public StockReservationService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task ReserveAsync(string operationId, IReadOnlyCollection<StockAdjustmentItemMessage> items, CancellationToken cancellationToken)
    {
        if (await HasProcessedOperationAsync(operationId, cancellationToken))
            return;

        foreach (var item in items)
        {
            var productModel = await _unitOfWork.GetRepository<ProductModel>().FindAsync(
                x => x.Id == item.ProductId && x.Status == ProductStatus.Active,
                false,
                cancellationToken);

            if (productModel is null)
                throw new InvalidOperationException($"Product {item.ProductId} was not found.");

            var product = productModel.ToDomain();
            var reduceStockResult = product.ReduceStock(item.Quantity);
            if (reduceStockResult.IsFailure)
                throw new InvalidOperationException(reduceStockResult.Error.Message);

            productModel.ApplyDomainState(product);
        }

        await RememberProcessedOperationAsync(operationId, "reserve", cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task ReleaseAsync(string operationId, IReadOnlyCollection<StockAdjustmentItemMessage> items, CancellationToken cancellationToken)
    {
        if (await HasProcessedOperationAsync(operationId, cancellationToken))
            return;

        foreach (var item in items)
        {
            var productModel = await _unitOfWork.GetRepository<ProductModel>().FindAsync(
                x => x.Id == item.ProductId && x.Status == ProductStatus.Active,
                false,
                cancellationToken);

            if (productModel is null)
                throw new InvalidOperationException($"Product {item.ProductId} was not found.");

            var product = productModel.ToDomain();
            var restockResult = product.Restock(item.Quantity);
            if (restockResult.IsFailure)
                throw new InvalidOperationException(restockResult.Error.Message);

            productModel.ApplyDomainState(product);
        }

        await RememberProcessedOperationAsync(operationId, "release", cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<bool> HasProcessedOperationAsync(string operationId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(operationId))
            return false;

        return await _unitOfWork.GetRepository<StockAdjustmentOperationModel>().FindAsync(
            x => x.OperationId == operationId,
            true,
            cancellationToken) is not null;
    }

    private Task RememberProcessedOperationAsync(string operationId, string adjustmentType, CancellationToken cancellationToken)
        => _unitOfWork.GetRepository<StockAdjustmentOperationModel>().AddAsync(
            new StockAdjustmentOperationModel
            {
                OperationId = operationId,
                AdjustmentType = adjustmentType
            },
            cancellationToken);
}
