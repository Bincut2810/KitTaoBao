using AutoMapper;
using FluentValidation;
using KitTaoBao.Application.DTOs.Common;
using KitTaoBao.Application.DTOs.Contact;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Contact.Queries;

public record GetContactMessagesQuery(PagedRequest Paging, bool? IsRead = null)
    : IRequest<Result<PagedResult<ContactMessageDto>>>;

public class GetContactMessagesQueryValidator : AbstractValidator<GetContactMessagesQuery>
{
    public GetContactMessagesQueryValidator()
    {
        RuleFor(x => x.Paging.PageNumber).GreaterThan(0);
        RuleFor(x => x.Paging.PageSize).InclusiveBetween(1, 100);
    }
}

public class GetContactMessagesQueryHandler
    : IRequestHandler<GetContactMessagesQuery, Result<PagedResult<ContactMessageDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetContactMessagesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PagedResult<ContactMessageDto>>> Handle(
        GetContactMessagesQuery request,
        CancellationToken cancellationToken)
    {
        var messages = request.IsRead.HasValue
            ? await _unitOfWork.ContactMessages.FindAsync(m => m.IsRead == request.IsRead.Value, cancellationToken)
            : await _unitOfWork.ContactMessages.GetAllAsync(cancellationToken);

        var ordered = messages.OrderByDescending(m => m.CreatedAt).ToList();
        var totalCount = ordered.Count;

        var pageItems = ordered
            .Skip((request.Paging.PageNumber - 1) * request.Paging.PageSize)
            .Take(request.Paging.PageSize)
            .ToList();

        var dtos = _mapper.Map<List<ContactMessageDto>>(pageItems);

        var result = new PagedResult<ContactMessageDto>(
            dtos,
            totalCount,
            request.Paging.PageNumber,
            request.Paging.PageSize);

        return Result.Success(result);
    }
}
