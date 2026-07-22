using AutoMapper;
using KitTaoBao.Application.DTOs.Products;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Products.Queries;

public record GetFeaturedProductsQuery(int Count = 8) : IRequest<Result<List<ProductListDto>>>;

public class GetFeaturedProductsQueryHandler : IRequestHandler<GetFeaturedProductsQuery, Result<List<ProductListDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetFeaturedProductsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<List<ProductListDto>>> Handle(
        GetFeaturedProductsQuery request,
        CancellationToken cancellationToken)
    {
        var count = request.Count <= 0 ? 8 : request.Count;
        var products = await _unitOfWork.Products.GetFeaturedAsync(count, cancellationToken);
        var dtos = _mapper.Map<List<ProductListDto>>(products);
        return Result.Success(dtos);
    }
}
