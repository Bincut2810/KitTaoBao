using FluentValidation;
using KitTaoBao.Application.Interfaces;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Entities;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Orders.Commands;

public record ConfirmPaymentCommand(Guid OrderId, string? Note) : IRequest<Result>;

public class ConfirmPaymentCommandValidator : AbstractValidator<ConfirmPaymentCommand>
{
    public ConfirmPaymentCommandValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty();
    }
}

public class ConfirmPaymentCommandHandler : IRequestHandler<ConfirmPaymentCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;
    private readonly ICurrentAdminService _currentAdminService;

    public ConfirmPaymentCommandHandler(
        IUnitOfWork unitOfWork,
        IAuditService auditService,
        ICurrentAdminService currentAdminService)
    {
        _unitOfWork = unitOfWork;
        _auditService = auditService;
        _currentAdminService = currentAdminService;
    }

    public async Task<Result> Handle(ConfirmPaymentCommand request, CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(request.OrderId, cancellationToken);
        if (order is null)
        {
            return Result.Failure("Không tìm thấy đơn hàng.");
        }

        if (order.Status != OrderStatus.WaitingConfirmation)
        {
            return Result.Failure("Đơn hàng không ở trạng thái chờ xác nhận thanh toán.");
        }

        var payment = order.Payments
            .Where(p => p.Status == PaymentStatus.AwaitingConfirmation)
            .OrderByDescending(p => p.CreatedAt)
            .FirstOrDefault();

        if (payment is null)
        {
            return Result.Failure("Không tìm thấy thông tin thanh toán cần xác nhận.");
        }

        var adminEmail = _currentAdminService.Email ?? "System";
        var now = DateTime.UtcNow;

        payment.Status = PaymentStatus.Confirmed;
        payment.ConfirmedAt = now;
        payment.ConfirmedBy = adminEmail;
        payment.Note = request.Note;

        order.Status = OrderStatus.Confirmed;
        order.ConfirmedAt = now;

        order.StatusHistory.Add(new OrderStatusHistory
        {
            OrderId = order.Id,
            FromStatus = OrderStatus.WaitingConfirmation,
            ToStatus = OrderStatus.Confirmed,
            Note = request.Note ?? "Đã xác nhận thanh toán.",
            ChangedBy = adminEmail,
            ChangedAt = now
        });

        _unitOfWork.Payments.Update(payment);
        _unitOfWork.Orders.Update(order);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(
            AuditAction.ConfirmPayment,
            "Payment",
            payment.Id,
            null,
            null,
            cancellationToken);

        return Result.Success();
    }
}
