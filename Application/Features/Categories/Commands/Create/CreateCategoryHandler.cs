using Application.Abstractions.Data;
using Application.Messaging;
using Microsoft.AspNetCore.Http;
using BuildingBlocks.Responses;
using Catalog.API.Application.Features.Categories.Mappers;
using Catalog.API.Application.Features.Categories.Responses;
using Catalog.API.Domain.Entities;
using Catalog.API.Infrastructure.Persistence.Models;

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
        var createResult = Category.Create(command.Request.Name);
        if (createResult.IsFailure)
            return Result<CategoryResponse>.Failure(StatusCodes.Status400BadRequest, "Unable to create category.");

        var category = createResult.Value;
        var categoryModel = category.ToPersistence();

        await _unitOfWork.GetRepository<CategoryModel>().AddAsync(categoryModel, cancellationToken);

        return Result<CategoryResponse>.Success(category.ToResponse());
    }
}
