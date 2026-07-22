using AutoMapper;
using FluentValidation;
using KitTaoBao.Application.DTOs.Orders;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Orders.Queries;

public record TrackOrderQuery(string OrderNumber, string PhoneNumber) : IRequest<Result<TrackOrderResultDto>>;

public class TrackOrderQueryValidator : AbstractValidator<TrackOrderQuery>
{
    public TrackOrderQueryValidator()
    {
        RuleFor(x => x.OrderNumber).NotEmpty().WithMessage("Vui lòng nhập mã đơn hàng.");
        RuleFor(x => x.PhoneNumber).NotEmpty().WithMessage("Vui lòng nhập số điện thoại.");
    }
}

public class TrackOrderQueryHandler : IRequestHandler<TrackOrderQuery, Result<TrackOrderResultDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public TrackOrderQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<TrackOrderResultDto>> Handle(TrackOrderQuery request, CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Orders.GetByOrderNumberAndPhoneAsync(
            request.OrderNumber.Trim(),
            request.PhoneNumber.Trim(),
            cancellationToken);

        if (order is null)
        {
            return Result.Failure<TrackOrderResultDto>(
                "Không tìm thấy đơn hàng. Vui lòng kiểm tra lại mã đơn hàng và số điện thoại.");
        }

        var dto = _mapper.Map<TrackOrderResultDto>(order);
        return Result.Success(dto);
    }
}
