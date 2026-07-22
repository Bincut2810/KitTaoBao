using AutoMapper;
using FluentValidation;
using KitTaoBao.Application.DTOs.Categories;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Categories.Queries;

public record GetCategoryBySlugQuery(string Slug) : IRequest<Result<CategoryDto>>;

public class GetCategoryBySlugQueryValidator : AbstractValidator<GetCategoryBySlugQuery>
{
    public GetCategoryBySlugQueryValidator()
    {
        RuleFor(x => x.Slug).NotEmpty();
    }
}

public class GetCategoryBySlugQueryHandler : IRequestHandler<GetCategoryBySlugQuery, Result<CategoryDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetCategoryBySlugQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<CategoryDto>> Handle(GetCategoryBySlugQuery request, CancellationToken cancellationToken)
    {
        var category = await _unitOfWork.Categories.GetBySlugAsync(request.Slug, cancellationToken);
        if (category is null)
        {
            return Result.Failure<CategoryDto>("Không tìm thấy danh mục.");
        }

        var dto = _mapper.Map<CategoryDto>(category);
        dto.ProductCount = await _unitOfWork.Products.CountAsync(p => p.CategoryId == category.Id, cancellationToken);

        return Result.Success(dto);
    }
}
