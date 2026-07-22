using AutoMapper;
using FluentValidation;
using KitTaoBao.Application.DTOs.Products;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Products.Queries;

public record GetProductBySlugQuery(string Slug) : IRequest<Result<ProductDetailDto>>;

public class GetProductBySlugQueryValidator : AbstractValidator<GetProductBySlugQuery>
{
    public GetProductBySlugQueryValidator()
    {
        RuleFor(x => x.Slug).NotEmpty();
    }
}

public class GetProductBySlugQueryHandler : IRequestHandler<GetProductBySlugQuery, Result<ProductDetailDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetProductBySlugQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<ProductDetailDto>> Handle(
        GetProductBySlugQuery request,
        CancellationToken cancellationToken)
    {
        var product = await _unitOfWork.Products.GetBySlugAsync(request.Slug, cancellationToken);

        if (product is null || product.Status != Domain.Enums.ProductStatus.Active)
        {
            return Result.Failure<ProductDetailDto>("Không tìm thấy sản phẩm.");
        }

        var dto = _mapper.Map<ProductDetailDto>(product);
        return Result.Success(dto);
    }
}
