using AutoMapper;
using KitTaoBao.Application.DTOs.Admin;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Orders.Queries;

public record GetDashboardStatsQuery : IRequest<Result<DashboardStatsDto>>;

public class GetDashboardStatsQueryHandler : IRequestHandler<GetDashboardStatsQuery, Result<DashboardStatsDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetDashboardStatsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<DashboardStatsDto>> Handle(
        GetDashboardStatsQuery request,
        CancellationToken cancellationToken)
    {
        var totalOrders = await _unitOfWork.Orders.CountAsync(null, cancellationToken);
        var pendingPayment = await _unitOfWork.Orders.CountAsync(o => o.Status == OrderStatus.PendingPayment, cancellationToken);
        var waitingConfirmation = await _unitOfWork.Orders.CountAsync(o => o.Status == OrderStatus.WaitingConfirmation, cancellationToken);
        var processing = await _unitOfWork.Orders.CountAsync(
            o => o.Status == OrderStatus.Confirmed
                 || o.Status == OrderStatus.PurchasingFromTaobao
                 || o.Status == OrderStatus.InternationalShipping
                 || o.Status == OrderStatus.ReadyForDelivery,
            cancellationToken);
        var completed = await _unitOfWork.Orders.CountAsync(o => o.Status == OrderStatus.Completed, cancellationToken);
        var cancelled = await _unitOfWork.Orders.CountAsync(o => o.Status == OrderStatus.Cancelled, cancellationToken);

        var completedOrders = await _unitOfWork.Orders.FindAsync(o => o.Status == OrderStatus.Completed, cancellationToken);
        var totalRevenue = completedOrders.Sum(o => o.TotalAmount);

        var totalCustomers = await _unitOfWork.Customers.CountAsync(null, cancellationToken);
        var totalProducts = await _unitOfWork.Products.CountAsync(null, cancellationToken);

        var recentOrdersPage = await _unitOfWork.Orders.GetPagedAsync(
            null, null, null, null, null, 1, 5, cancellationToken);
        var recentOrders = _mapper.Map<List<RecentOrderDto>>(recentOrdersPage.Items);

        var stats = new DashboardStatsDto
        {
            TotalOrders = totalOrders,
            PendingPaymentOrders = pendingPayment,
            WaitingConfirmationOrders = waitingConfirmation,
            ProcessingOrders = processing,
            CompletedOrders = completed,
            CancelledOrders = cancelled,
            TotalRevenue = totalRevenue,
            TotalCustomers = totalCustomers,
            TotalProducts = totalProducts,
            RecentOrders = recentOrders
        };

        return Result.Success(stats);
    }
}
