using AutoMapper;
using FluentValidation;
using KitTaoBao.Application.DTOs.Audit;
using KitTaoBao.Application.DTOs.Common;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Audit.Queries;

public record GetAuditLogsPagedQuery(
    PagedRequest Paging,
    AuditAction? Action = null,
    string? EntityType = null) : IRequest<Result<PagedResult<AuditLogDto>>>;

public class GetAuditLogsPagedQueryValidator : AbstractValidator<GetAuditLogsPagedQuery>
{
    public GetAuditLogsPagedQueryValidator()
    {
        RuleFor(x => x.Paging.PageNumber).GreaterThan(0);
        RuleFor(x => x.Paging.PageSize).InclusiveBetween(1, 100);
    }
}

public class GetAuditLogsPagedQueryHandler : IRequestHandler<GetAuditLogsPagedQuery, Result<PagedResult<AuditLogDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAuditLogsPagedQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PagedResult<AuditLogDto>>> Handle(
        GetAuditLogsPagedQuery request,
        CancellationToken cancellationToken)
    {
        var logs = await _unitOfWork.AuditLogs.FindAsync(
            log => (!request.Action.HasValue || log.Action == request.Action.Value)
                   && (string.IsNullOrWhiteSpace(request.EntityType) || log.EntityType == request.EntityType),
            cancellationToken);

        var ordered = logs.OrderByDescending(l => l.CreatedAt).ToList();
        var totalCount = ordered.Count;

        var pageItems = ordered
            .Skip((request.Paging.PageNumber - 1) * request.Paging.PageSize)
            .Take(request.Paging.PageSize)
            .ToList();

        var dtos = _mapper.Map<List<AuditLogDto>>(pageItems);

        var result = new PagedResult<AuditLogDto>(dtos, totalCount, request.Paging.PageNumber, request.Paging.PageSize);
        return Result.Success(result);
    }
}
