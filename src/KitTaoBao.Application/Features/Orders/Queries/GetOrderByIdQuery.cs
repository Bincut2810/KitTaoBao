using AutoMapper;
using FluentValidation;
using KitTaoBao.Application.DTOs.Orders;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Orders.Queries;

public record GetOrderByIdQuery(Guid Id) : IRequest<Result<OrderDetailDto>>;

public class GetOrderByIdQueryValidator : AbstractValidator<GetOrderByIdQuery>
{
    public GetOrderByIdQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, Result<OrderDetailDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetOrderByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<OrderDetailDto>> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(request.Id, cancellationToken);
        if (order is null)
        {
            return Result.Failure<OrderDetailDto>("Không tìm thấy đơn hàng.");
        }

        var dto = _mapper.Map<OrderDetailDto>(order);
        return Result.Success(dto);
    }
}
