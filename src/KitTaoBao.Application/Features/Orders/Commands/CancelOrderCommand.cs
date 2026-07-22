using FluentValidation;
using KitTaoBao.Application.Interfaces;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Entities;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Orders.Commands;

public record CancelOrderCommand(Guid OrderId, string? Reason) : IRequest<Result>;

public class CancelOrderCommandValidator : AbstractValidator<CancelOrderCommand>
{
    public CancelOrderCommandValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty();
    }
}

public class CancelOrderCommandHandler : IRequestHandler<CancelOrderCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;
    private readonly ICurrentAdminService _currentAdminService;

    public CancelOrderCommandHandler(
        IUnitOfWork unitOfWork,
        IAuditService auditService,
        ICurrentAdminService currentAdminService)
    {
        _unitOfWork = unitOfWork;
        _auditService = auditService;
        _currentAdminService = currentAdminService;
    }

    public async Task<Result> Handle(CancelOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(request.OrderId, cancellationToken);
        if (order is null)
        {
            return Result.Failure("Không tìm thấy đơn hàng.");
        }

        if (order.Status == OrderStatus.Completed || order.Status == OrderStatus.Cancelled)
        {
            return Result.Failure("Không thể hủy đơn hàng ở trạng thái hiện tại.");
        }

        var actor = _currentAdminService.IsAuthenticated ? _currentAdminService.Email ?? "Admin" : "Customer";
        var fromStatus = order.Status;

        order.Status = OrderStatus.Cancelled;

        foreach (var payment in order.Payments.Where(p =>
                     p.Status == PaymentStatus.Pending || p.Status == PaymentStatus.AwaitingConfirmation))
        {
            payment.Status = PaymentStatus.Rejected;
            payment.Note = request.Reason;
            _unitOfWork.Payments.Update(payment);
        }

        order.StatusHistory.Add(new OrderStatusHistory
        {
            OrderId = order.Id,
            FromStatus = fromStatus,
            ToStatus = OrderStatus.Cancelled,
            Note = request.Reason ?? "Đơn hàng đã bị hủy.",
            ChangedBy = actor,
            ChangedAt = DateTime.UtcNow
        });

        _unitOfWork.Orders.Update(order);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(
            AuditAction.UpdateStatus,
            "Order",
            order.Id,
            fromStatus.ToString(),
            OrderStatus.Cancelled.ToString(),
            cancellationToken);

        return Result.Success();
    }
}
