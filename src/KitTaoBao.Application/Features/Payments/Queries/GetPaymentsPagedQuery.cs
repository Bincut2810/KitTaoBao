using AutoMapper;
using FluentValidation;
using KitTaoBao.Application.DTOs.Common;
using KitTaoBao.Application.DTOs.Payments;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Payments.Queries;

public record GetPaymentsPagedQuery(PagedRequest Paging, PaymentStatus? Status = null)
    : IRequest<Result<PagedResult<PaymentDto>>>;

public class GetPaymentsPagedQueryValidator : AbstractValidator<GetPaymentsPagedQuery>
{
    public GetPaymentsPagedQueryValidator()
    {
        RuleFor(x => x.Paging.PageNumber).GreaterThan(0);
        RuleFor(x => x.Paging.PageSize).InclusiveBetween(1, 100);
    }
}

public class GetPaymentsPagedQueryHandler : IRequestHandler<GetPaymentsPagedQuery, Result<PagedResult<PaymentDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetPaymentsPagedQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PagedResult<PaymentDto>>> Handle(
        GetPaymentsPagedQuery request,
        CancellationToken cancellationToken)
    {
        var payments = request.Status.HasValue
            ? await _unitOfWork.Payments.FindAsync(p => p.Status == request.Status.Value, cancellationToken)
            : await _unitOfWork.Payments.GetAllAsync(cancellationToken);

        var ordered = payments.OrderByDescending(p => p.CreatedAt).ToList();
        var totalCount = ordered.Count;

        var pageItems = ordered
            .Skip((request.Paging.PageNumber - 1) * request.Paging.PageSize)
            .Take(request.Paging.PageSize)
            .ToList();

        var dtos = new List<PaymentDto>();
        foreach (var payment in pageItems)
        {
            var dto = _mapper.Map<PaymentDto>(payment);

            var order = await _unitOfWork.Orders.GetByIdAsync(payment.OrderId, cancellationToken);
            dto.OrderNumber = order?.OrderNumber;

            dtos.Add(dto);
        }

        var result = new PagedResult<PaymentDto>(dtos, totalCount, request.Paging.PageNumber, request.Paging.PageSize);
        return Result.Success(result);
    }
}
