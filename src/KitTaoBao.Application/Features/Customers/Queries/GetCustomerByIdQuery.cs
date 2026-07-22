using AutoMapper;
using FluentValidation;
using KitTaoBao.Application.DTOs.Customers;
using KitTaoBao.Application.DTOs.Orders;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Customers.Queries;

public record GetCustomerByIdQuery(Guid Id) : IRequest<Result<CustomerDetailDto>>;

public class GetCustomerByIdQueryValidator : AbstractValidator<GetCustomerByIdQuery>
{
    public GetCustomerByIdQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public class GetCustomerByIdQueryHandler : IRequestHandler<GetCustomerByIdQuery, Result<CustomerDetailDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetCustomerByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<CustomerDetailDto>> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        var customer = await _unitOfWork.Customers.GetByIdAsync(request.Id, cancellationToken);
        if (customer is null)
        {
            return Result.Failure<CustomerDetailDto>("Không tìm thấy khách hàng.");
        }

        var dto = _mapper.Map<CustomerDetailDto>(customer);

        var orders = await _unitOfWork.Orders.FindAsync(o => o.CustomerId == customer.Id, cancellationToken);
        var orderedList = orders.OrderByDescending(o => o.CreatedAt).ToList();

        dto.OrderCount = orderedList.Count;
        dto.TotalSpent = orderedList.Where(o => o.Status == OrderStatus.Completed).Sum(o => o.TotalAmount);
        dto.Orders = _mapper.Map<List<OrderListDto>>(orderedList);

        return Result.Success(dto);
    }
}
