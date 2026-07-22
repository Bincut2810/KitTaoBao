using AutoMapper;
using FluentValidation;
using KitTaoBao.Application.DTOs.Common;
using KitTaoBao.Application.DTOs.Products;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Products.Queries;

public record GetProductsQuery(
    PagedRequest Paging,
    string? SearchTerm = null,
    Guid? CategoryId = null,
    ProductStatus? Status = null) : IRequest<Result<PagedResult<ProductListDto>>>;

public class GetProductsQueryValidator : AbstractValidator<GetProductsQuery>
{
    public GetProductsQueryValidator()
    {
        RuleFor(x => x.Paging.PageNumber).GreaterThan(0);
        RuleFor(x => x.Paging.PageSize).InclusiveBetween(1, 100);
    }
}

public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, Result<PagedResult<ProductListDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetProductsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PagedResult<ProductListDto>>> Handle(
        GetProductsQuery request,
        CancellationToken cancellationToken)
    {
        var paged = await _unitOfWork.Products.SearchPagedAsync(
            request.SearchTerm,
            request.CategoryId,
            request.Status,
            request.Paging.PageNumber,
            request.Paging.PageSize,
            cancellationToken);

        var dtos = _mapper.Map<List<ProductListDto>>(paged.Items);

        var result = new PagedResult<ProductListDto>(
            dtos,
            paged.TotalCount,
            paged.PageNumber,
            paged.PageSize);

        return Result.Success(result);
    }
}
