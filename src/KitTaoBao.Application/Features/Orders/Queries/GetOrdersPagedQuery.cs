using AutoMapper;
using FluentValidation;
using KitTaoBao.Application.DTOs.Common;
using KitTaoBao.Application.DTOs.Orders;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Orders.Queries;

public record GetOrdersPagedQuery(
    PagedRequest Paging,
    OrderStatus? Status = null,
    string? SearchTerm = null,
    DateTime? FromDate = null,
    DateTime? ToDate = null,
    Guid? CustomerId = null) : IRequest<Result<PagedResult<OrderListDto>>>;

public class GetOrdersPagedQueryValidator : AbstractValidator<GetOrdersPagedQuery>
{
    public GetOrdersPagedQueryValidator()
    {
        RuleFor(x => x.Paging.PageNumber).GreaterThan(0);
        RuleFor(x => x.Paging.PageSize).InclusiveBetween(1, 100);
    }
}

public class GetOrdersPagedQueryHandler : IRequestHandler<GetOrdersPagedQuery, Result<PagedResult<OrderListDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetOrdersPagedQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PagedResult<OrderListDto>>> Handle(
        GetOrdersPagedQuery request,
        CancellationToken cancellationToken)
    {
        var paged = await _unitOfWork.Orders.GetPagedAsync(
            request.Status,
            request.SearchTerm,
            request.FromDate,
            request.ToDate,
            request.CustomerId,
            request.Paging.PageNumber,
            request.Paging.PageSize,
            cancellationToken);

        var dtos = _mapper.Map<List<OrderListDto>>(paged.Items);

        var result = new PagedResult<OrderListDto>(dtos, paged.TotalCount, paged.PageNumber, paged.PageSize);
        return Result.Success(result);
    }
}
