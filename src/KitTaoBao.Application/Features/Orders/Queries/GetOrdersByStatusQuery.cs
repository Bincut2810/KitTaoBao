using AutoMapper;
using KitTaoBao.Application.DTOs.Orders;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Orders.Queries;

public record GetOrdersByStatusQuery(OrderStatus Status) : IRequest<Result<List<OrderListDto>>>;

public class GetOrdersByStatusQueryHandler : IRequestHandler<GetOrdersByStatusQuery, Result<List<OrderListDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetOrdersByStatusQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<List<OrderListDto>>> Handle(
        GetOrdersByStatusQuery request,
        CancellationToken cancellationToken)
    {
        var orders = await _unitOfWork.Orders.FindAsync(o => o.Status == request.Status, cancellationToken);
        var sorted = orders.OrderByDescending(o => o.CreatedAt).ToList();
        var dtos = _mapper.Map<List<OrderListDto>>(sorted);
        return Result.Success(dtos);
    }
}
