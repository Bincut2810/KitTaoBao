using FluentValidation;
using KitTaoBao.Application.Interfaces;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Entities;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Orders.Commands;

public record UpdateOrderStatusCommand(Guid OrderId, OrderStatus NewStatus, string? Note) : IRequest<Result>;

public class UpdateOrderStatusCommandValidator : AbstractValidator<UpdateOrderStatusCommand>
{
    public UpdateOrderStatusCommandValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty();
        RuleFor(x => x.NewStatus).IsInEnum();
    }
}

public class UpdateOrderStatusCommandHandler : IRequestHandler<UpdateOrderStatusCommand, Result>
{
    private static readonly Dictionary<OrderStatus, OrderStatus[]> AllowedTransitions = new()
    {
        [OrderStatus.PendingPayment] = new[] { OrderStatus.WaitingConfirmation, OrderStatus.Cancelled },
        [OrderStatus.WaitingConfirmation] = new[] { OrderStatus.Confirmed, OrderStatus.PendingPayment, OrderStatus.Cancelled },
        [OrderStatus.Confirmed] = new[] { OrderStatus.PurchasingFromTaobao, OrderStatus.Cancelled },
        [OrderStatus.PurchasingFromTaobao] = new[] { OrderStatus.InternationalShipping, OrderStatus.Cancelled },
        [OrderStatus.InternationalShipping] = new[] { OrderStatus.ReadyForDelivery, OrderStatus.Cancelled },
        [OrderStatus.ReadyForDelivery] = new[] { OrderStatus.Completed, OrderStatus.Cancelled },
        [OrderStatus.Completed] = Array.Empty<OrderStatus>(),
        [OrderStatus.Cancelled] = Array.Empty<OrderStatus>()
    };

    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;
    private readonly ICurrentAdminService _currentAdminService;

    public UpdateOrderStatusCommandHandler(
        IUnitOfWork unitOfWork,
        IAuditService auditService,
        ICurrentAdminService currentAdminService)
    {
        _unitOfWork = unitOfWork;
        _auditService = auditService;
        _currentAdminService = currentAdminService;
    }

    public async Task<Result> Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(request.OrderId, cancellationToken);
        if (order is null)
        {
            return Result.Failure("Không tìm thấy đơn hàng.");
        }

        if (order.Status == request.NewStatus)
        {
            return Result.Failure("Đơn hàng đã ở trạng thái này.");
        }

        if (!AllowedTransitions.TryGetValue(order.Status, out var allowedNextStatuses) ||
            !allowedNextStatuses.Contains(request.NewStatus))
        {
            return Result.Failure($"Không thể chuyển đơn hàng từ trạng thái \"{order.Status}\" sang \"{request.NewStatus}\".");
        }

        var adminEmail = _currentAdminService.Email ?? "System";
        var fromStatus = order.Status;

        order.Status = request.NewStatus;
        if (request.NewStatus == OrderStatus.Completed)
        {
            order.ConfirmedAt ??= DateTime.UtcNow;
        }

        order.StatusHistory.Add(new OrderStatusHistory
        {
            OrderId = order.Id,
            FromStatus = fromStatus,
            ToStatus = request.NewStatus,
            Note = request.Note,
            ChangedBy = adminEmail,
            ChangedAt = DateTime.UtcNow
        });

        _unitOfWork.Orders.Update(order);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(
            AuditAction.UpdateStatus,
            "Order",
            order.Id,
            fromStatus.ToString(),
            request.NewStatus.ToString(),
            cancellationToken);

        return Result.Success();
    }
}
