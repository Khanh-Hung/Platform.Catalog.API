using Microsoft.AspNetCore.Http;
using Application.Abstractions.Data;
using Application.Messaging;
using BuildingBlocks.Responses;
using Catalog.API.Application.Features.Categories.Mappers;
using Catalog.API.Application.Features.Categories.Responses;
using Catalog.API.Domain.Enums;
using Catalog.API.Infrastructure.Persistence.Models;

namespace Catalog.API.Application.Features.Categories.Commands.Update;

public sealed class UpdateCategoryHandler : ICommandHandler<UpdateCategoryCommand, CategoryResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCategoryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<CategoryResponse>> Handle(UpdateCategoryCommand command, CancellationToken cancellationToken)
    {
        var categoryModel = await _unitOfWork
            .GetRepository<CategoryModel>()
            .FindAsync(
                x => x.Id == command.CategoryId && x.Status == CategoryStatus.Active,
                false,
                cancellationToken);

        if (categoryModel is null)
            return Result<CategoryResponse>.Failure(StatusCodes.Status404NotFound, "Category not found.");

        var category = categoryModel.ToDomain();
        var updateResult = category.UpdateName(command.Request.Name);
        if (updateResult.IsFailure)
            return Result<CategoryResponse>.Failure(StatusCodes.Status400BadRequest, "Unable to update category.");

        categoryModel.ApplyDomainState(category);
        _unitOfWork.GetRepository<CategoryModel>().Update(categoryModel);

        return Result<CategoryResponse>.Success(category.ToResponse());
    }
}
