using Application.Abstractions.Data;
using Application.Messaging;
using Microsoft.AspNetCore.Http;
using BuildingBlocks.Responses;
using Catalog.API.Application.Features.Categories.Mappers;
using Catalog.API.Application.Features.Categories.Responses;
using Catalog.API.Domain.Entities;
using Catalog.API.Domain.Enums;
using Catalog.API.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Application.Features.Categories.Commands.Create;

public sealed class CreateCategoryHandler : ICommandHandler<CreateCategoryCommand, CategoryResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateCategoryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<CategoryResponse>> Handle(CreateCategoryCommand command, CancellationToken cancellationToken)
    {
        var normalizedName = command.Request.Name.Trim();
        var existingCategory = await _unitOfWork
            .GetRepository<CategoryModel>()
            .FindAsync(
                x => x.Status == CategoryStatus.Active && EF.Functions.ILike(x.Name, normalizedName),
                true,
                cancellationToken);

        if (existingCategory is not null)
        {
            return Result<CategoryResponse>.Failure(StatusCodes.Status409Conflict, "Category already exists.");
        }

        var createResult = Category.Create(command.Request.Name);
        if (createResult.IsFailure)
            return Result<CategoryResponse>.Failure(StatusCodes.Status400BadRequest, "Unable to create category.");

        var category = createResult.Value;
        var categoryModel = category.ToPersistence();

        await _unitOfWork.GetRepository<CategoryModel>().AddAsync(categoryModel, cancellationToken);

        return Result<CategoryResponse>.Success(category.ToResponse());
    }
}
