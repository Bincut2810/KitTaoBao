using AutoMapper;
using FluentValidation;
using KitTaoBao.Application.DTOs.Homepage;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Homepage.Queries;

public record GetHomepageSectionByIdQuery(Guid Id) : IRequest<Result<HomepageSectionDto>>;

public class GetHomepageSectionByIdQueryValidator : AbstractValidator<GetHomepageSectionByIdQuery>
{
    public GetHomepageSectionByIdQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public class GetHomepageSectionByIdQueryHandler
    : IRequestHandler<GetHomepageSectionByIdQuery, Result<HomepageSectionDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetHomepageSectionByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<HomepageSectionDto>> Handle(
        GetHomepageSectionByIdQuery request,
        CancellationToken cancellationToken)
    {
        var section = await _unitOfWork.HomepageSections.GetByIdAsync(request.Id, cancellationToken);
        if (section is null)
        {
            return Result.Failure<HomepageSectionDto>("Không tìm thấy mục nội dung.");
        }

        return Result.Success(_mapper.Map<HomepageSectionDto>(section));
    }
}
