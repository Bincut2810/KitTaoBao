using FluentValidation;
using KitTaoBao.Application.Interfaces;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Orders.Commands;

public record SubmitPaymentTransferCommand(
    Guid OrderId,
    Stream? ScreenshotStream,
    string? ScreenshotFileName) : IRequest<Result>;

public class SubmitPaymentTransferCommandValidator : AbstractValidator<SubmitPaymentTransferCommand>
{
    public SubmitPaymentTransferCommandValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty();

        RuleFor(x => x.ScreenshotFileName)
            .NotEmpty()
            .When(x => x.ScreenshotStream is not null)
            .WithMessage("Tên file ảnh không hợp lệ.");
    }
}

public class SubmitPaymentTransferCommandHandler : IRequestHandler<SubmitPaymentTransferCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICloudinaryService _cloudinaryService;
    private readonly IAuditService _auditService;

    public SubmitPaymentTransferCommandHandler(
        IUnitOfWork unitOfWork,
        ICloudinaryService cloudinaryService,
        IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _cloudinaryService = cloudinaryService;
        _auditService = auditService;
    }

    public async Task<Result> Handle(SubmitPaymentTransferCommand request, CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(request.OrderId, cancellationToken);
        if (order is null)
        {
            return Result.Failure("Không tìm thấy đơn hàng.");
        }

        if (order.Status != OrderStatus.PendingPayment)
        {
            return Result.Failure("Đơn hàng không ở trạng thái chờ thanh toán.");
        }

        if (DateTime.UtcNow > order.PaymentExpiresAt)
        {
            return Result.Failure("Đã hết thời gian thanh toán cho đơn hàng này.");
        }

        var payment = order.Payments
            .Where(p => p.Status == PaymentStatus.Pending)
            .OrderByDescending(p => p.CreatedAt)
            .FirstOrDefault();

        if (payment is null)
        {
            return Result.Failure("Không tìm thấy thông tin thanh toán của đơn hàng.");
        }

        if (request.ScreenshotStream is not null && !string.IsNullOrWhiteSpace(request.ScreenshotFileName))
        {
            try
            {
                var uploadResult = await _cloudinaryService.UploadImageAsync(
                    request.ScreenshotStream,
                    request.ScreenshotFileName,
                    "payments",
                    cancellationToken);

                payment.ScreenshotUrl = uploadResult.Url;
                payment.ScreenshotPublicId = uploadResult.PublicId;
            }
            catch (InvalidOperationException ex)
            {
                return Result.Failure(ex.Message);
            }
        }

        payment.Status = PaymentStatus.AwaitingConfirmation;
        order.Status = OrderStatus.WaitingConfirmation;

        order.StatusHistory.Add(new Domain.Entities.OrderStatusHistory
        {
            OrderId = order.Id,
            FromStatus = OrderStatus.PendingPayment,
            ToStatus = OrderStatus.WaitingConfirmation,
            Note = "Khách hàng đã gửi thông tin chuyển khoản.",
            ChangedBy = "Customer",
            ChangedAt = DateTime.UtcNow
        });

        _unitOfWork.Payments.Update(payment);
        _unitOfWork.Orders.Update(order);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(
            AuditAction.Update,
            "Payment",
            payment.Id,
            null,
            null,
            cancellationToken);

        return Result.Success();
    }
}
