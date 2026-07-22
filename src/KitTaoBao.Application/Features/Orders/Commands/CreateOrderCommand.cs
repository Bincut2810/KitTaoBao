using System.Text.Json;
using AutoMapper;
using FluentValidation;
using KitTaoBao.Application.DTOs.Orders;
using KitTaoBao.Application.Interfaces;
using KitTaoBao.Application.Options;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Constants;
using KitTaoBao.Domain.Entities;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;
using Microsoft.Extensions.Options;

namespace KitTaoBao.Application.Features.Orders.Commands;

public record CreateOrderCommand(CreateOrderDto Dto) : IRequest<Result<OrderDetailDto>>;

public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.Dto.Customer.FullName)
            .NotEmpty().WithMessage("Vui lòng nhập họ tên.")
            .MaximumLength(255);

        RuleFor(x => x.Dto.Customer.PhoneNumber)
            .NotEmpty().WithMessage("Vui lòng nhập số điện thoại.")
            .Matches(@"^(0|\+84)[0-9]{9,10}$").WithMessage("Số điện thoại không hợp lệ.");

        RuleFor(x => x.Dto.Customer.Email)
            .EmailAddress().WithMessage("Email không hợp lệ.")
            .When(x => !string.IsNullOrWhiteSpace(x.Dto.Customer.Email));

        RuleFor(x => x.Dto.Customer.Province).NotEmpty().WithMessage("Vui lòng nhập tỉnh/thành phố.");
        RuleFor(x => x.Dto.Customer.District).NotEmpty().WithMessage("Vui lòng nhập quận/huyện.");
        RuleFor(x => x.Dto.Customer.Ward).NotEmpty().WithMessage("Vui lòng nhập phường/xã.");
        RuleFor(x => x.Dto.Customer.DetailedAddress).NotEmpty().WithMessage("Vui lòng nhập địa chỉ chi tiết.");

        RuleFor(x => x.Dto.Items).NotEmpty().WithMessage("Đơn hàng phải có ít nhất một sản phẩm.");

        RuleForEach(x => x.Dto.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductId).NotEmpty();
            item.RuleFor(i => i.Quantity).GreaterThan(0).WithMessage("Số lượng phải lớn hơn 0.");
        });
    }
}

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Result<OrderDetailDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISettingsService _settingsService;
    private readonly IVietQrService _vietQrService;
    private readonly IAuditService _auditService;
    private readonly IMapper _mapper;
    private readonly PaymentOptions _payment;

    public CreateOrderCommandHandler(
        IUnitOfWork unitOfWork,
        ISettingsService settingsService,
        IVietQrService vietQrService,
        IAuditService auditService,
        IMapper mapper,
        IOptions<PaymentOptions> paymentOptions)
    {
        _unitOfWork = unitOfWork;
        _settingsService = settingsService;
        _vietQrService = vietQrService;
        _auditService = auditService;
        _mapper = mapper;
        _payment = paymentOptions.Value;
    }

    public async Task<Result<OrderDetailDto>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        var orderItems = new List<OrderItem>();
        decimal subTotal = 0;
        decimal totalWeight = 0;

        foreach (var item in dto.Items)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId, cancellationToken);
            if (product is null)
            {
                return Result.Failure<OrderDetailDto>($"Sản phẩm không tồn tại hoặc đã bị xóa.");
            }

            if (product.Status != ProductStatus.Active)
            {
                return Result.Failure<OrderDetailDto>($"Sản phẩm \"{product.Name}\" hiện không có sẵn để đặt hàng.");
            }

            var lineTotal = product.Price * item.Quantity;
            subTotal += lineTotal;
            totalWeight += product.Weight * item.Quantity;

            var primaryImage = product.Images
                .Where(i => !i.IsDeleted)
                .OrderByDescending(i => i.IsPrimary)
                .ThenBy(i => i.SortOrder)
                .FirstOrDefault();

            orderItems.Add(new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                ProductChineseName = product.ChineseName,
                UnitPrice = product.Price,
                Quantity = item.Quantity,
                Weight = product.Weight,
                ProductImageUrl = primaryImage?.Url,
                TaobaoUrl = product.TaobaoUrl
            });
        }

        var shippingFee = await _settingsService.GetShippingFeeAsync(totalWeight, cancellationToken);
        var depositPercentage = await _settingsService.GetDepositPercentageAsync(cancellationToken);

        var totalAmount = subTotal + shippingFee;
        var depositAmount = Math.Round(totalAmount * depositPercentage / 100m, 0, MidpointRounding.AwayFromZero);
        var remainingBalance = totalAmount - depositAmount;

        var existingCustomers = await _unitOfWork.Customers.FindAsync(
            c => c.PhoneNumber == dto.Customer.PhoneNumber,
            cancellationToken);
        var customer = existingCustomers.FirstOrDefault();

        if (customer is null)
        {
            customer = new Customer
            {
                FullName = dto.Customer.FullName,
                PhoneNumber = dto.Customer.PhoneNumber,
                Email = dto.Customer.Email,
                Province = dto.Customer.Province,
                District = dto.Customer.District,
                Ward = dto.Customer.Ward,
                DetailedAddress = dto.Customer.DetailedAddress
            };

            await _unitOfWork.Customers.AddAsync(customer, cancellationToken);
        }
        else
        {
            customer.FullName = dto.Customer.FullName;
            customer.Email = dto.Customer.Email ?? customer.Email;
            customer.Province = dto.Customer.Province;
            customer.District = dto.Customer.District;
            customer.Ward = dto.Customer.Ward;
            customer.DetailedAddress = dto.Customer.DetailedAddress;

            _unitOfWork.Customers.Update(customer);
        }

        var orderNumber = await GenerateUniqueOrderNumberAsync(cancellationToken);
        var transferContent = AppConstants.BuildTransferContent(orderNumber);
        var paymentExpiresAt = DateTime.UtcNow.AddMinutes(AppConstants.PaymentTimeoutMinutes);

        var order = new Order
        {
            OrderNumber = orderNumber,
            CustomerId = customer.Id,
            Customer = customer,
            Status = OrderStatus.PendingPayment,
            SubTotal = subTotal,
            ShippingFee = shippingFee,
            TotalAmount = totalAmount,
            DepositPercentage = depositPercentage,
            DepositAmount = depositAmount,
            RemainingBalance = remainingBalance,
            Note = dto.Note,
            PaymentExpiresAt = paymentExpiresAt
        };

        foreach (var item in orderItems)
        {
            order.Items.Add(item);
        }

        var vietQrUrl = _vietQrService.GenerateQrUrl(depositAmount, transferContent);

        var payment = new Payment
        {
            OrderId = order.Id,
            Amount = depositAmount,
            TransferContent = transferContent,
            Status = PaymentStatus.Pending,
            VietQrUrl = vietQrUrl,
            BankName = _payment.BankName,
            AccountNumber = _payment.AccountNumber,
            AccountName = _payment.AccountName
        };

        order.Payments.Add(payment);

        order.StatusHistory.Add(new OrderStatusHistory
        {
            OrderId = order.Id,
            FromStatus = null,
            ToStatus = OrderStatus.PendingPayment,
            Note = "Đơn hàng được tạo.",
            ChangedBy = "System",
            ChangedAt = DateTime.UtcNow
        });

        await _unitOfWork.Orders.AddAsync(order, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(
            AuditAction.Create,
            "Order",
            order.Id,
            null,
            JsonSerializer.Serialize(new { order.OrderNumber, order.TotalAmount, order.Status }),
            cancellationToken);

        var resultDto = _mapper.Map<OrderDetailDto>(order);
        return Result.Success(resultDto);
    }

    private async Task<string> GenerateUniqueOrderNumberAsync(CancellationToken cancellationToken)
    {
        var todayCount = await _unitOfWork.Orders.CountAsync(
            o => o.CreatedAt.Date == DateTime.UtcNow.Date,
            cancellationToken);

        var sequence = todayCount + 1;
        string orderNumber;

        while (true)
        {
            orderNumber = AppConstants.BuildOrderNumber(sequence);
            var exists = await _unitOfWork.Orders.ExistsAsync(o => o.OrderNumber == orderNumber, cancellationToken);
            if (!exists)
            {
                return orderNumber;
            }

            sequence++;
        }
    }
}
