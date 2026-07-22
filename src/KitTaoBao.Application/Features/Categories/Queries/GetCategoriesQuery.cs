using AutoMapper;
using KitTaoBao.Application.DTOs.Categories;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Categories.Queries;

public record GetCategoriesQuery(bool ActiveOnly = false) : IRequest<Result<List<CategoryListDto>>>;

public class GetCategoriesQueryHandler : IRequestHandler<GetCategoriesQuery, Result<List<CategoryListDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetCategoriesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<List<CategoryListDto>>> Handle(
        GetCategoriesQuery request,
        CancellationToken cancellationToken)
    {
        if (request.ActiveOnly)
        {
            var activeCategories = await _unitOfWork.Categories.GetActiveWithProductCountAsync(cancellationToken);
            var dtos = activeCategories
                .Select(c =>
                {
                    var dto = _mapper.Map<CategoryListDto>(c.Category);
                    dto.ProductCount = c.ProductCount;
                    return dto;
                })
                .OrderBy(c => c.SortOrder)
                .ToList();

            return Result.Success(dtos);
        }

        var categories = await _unitOfWork.Categories.GetAllAsync(cancellationToken);
        var allDtos = new List<CategoryListDto>();

        foreach (var category in categories.OrderBy(c => c.SortOrder))
        {
            var dto = _mapper.Map<CategoryListDto>(category);
            dto.ProductCount = await _unitOfWork.Products.CountAsync(p => p.CategoryId == category.Id, cancellationToken);
            allDtos.Add(dto);
        }

        return Result.Success(allDtos);
    }
}
