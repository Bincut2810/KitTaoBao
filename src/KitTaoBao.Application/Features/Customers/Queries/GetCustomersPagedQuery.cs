using AutoMapper;
using FluentValidation;
using KitTaoBao.Application.DTOs.Common;
using KitTaoBao.Application.DTOs.Customers;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Customers.Queries;

public record GetCustomersPagedQuery(PagedRequest Paging, string? SearchTerm = null)
    : IRequest<Result<PagedResult<CustomerDto>>>;

public class GetCustomersPagedQueryValidator : AbstractValidator<GetCustomersPagedQuery>
{
    public GetCustomersPagedQueryValidator()
    {
        RuleFor(x => x.Paging.PageNumber).GreaterThan(0);
        RuleFor(x => x.Paging.PageSize).InclusiveBetween(1, 100);
    }
}

public class GetCustomersPagedQueryHandler : IRequestHandler<GetCustomersPagedQuery, Result<PagedResult<CustomerDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetCustomersPagedQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PagedResult<CustomerDto>>> Handle(
        GetCustomersPagedQuery request,
        CancellationToken cancellationToken)
    {
        var customers = string.IsNullOrWhiteSpace(request.SearchTerm)
            ? await _unitOfWork.Customers.GetAllAsync(cancellationToken)
            : await _unitOfWork.Customers.FindAsync(
                c => c.FullName.Contains(request.SearchTerm) || c.PhoneNumber.Contains(request.SearchTerm),
                cancellationToken);

        var ordered = customers.OrderByDescending(c => c.CreatedAt).ToList();
        var totalCount = ordered.Count;

        var pageItems = ordered
            .Skip((request.Paging.PageNumber - 1) * request.Paging.PageSize)
            .Take(request.Paging.PageSize)
            .ToList();

        var dtos = new List<CustomerDto>();
        foreach (var customer in pageItems)
        {
            var dto = _mapper.Map<CustomerDto>(customer);
            dto.OrderCount = await _unitOfWork.Orders.CountAsync(o => o.CustomerId == customer.Id, cancellationToken);

            var orders = await _unitOfWork.Orders.FindAsync(
                o => o.CustomerId == customer.Id && o.Status == OrderStatus.Completed,
                cancellationToken);
            dto.TotalSpent = orders.Sum(o => o.TotalAmount);

            dtos.Add(dto);
        }

        var result = new PagedResult<CustomerDto>(dtos, totalCount, request.Paging.PageNumber, request.Paging.PageSize);
        return Result.Success(result);
    }
}
