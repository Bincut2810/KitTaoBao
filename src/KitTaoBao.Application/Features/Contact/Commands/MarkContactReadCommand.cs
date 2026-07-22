using FluentValidation;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Contact.Commands;

public record MarkContactReadCommand(Guid Id) : IRequest<Result>;

public class MarkContactReadCommandValidator : AbstractValidator<MarkContactReadCommand>
{
    public MarkContactReadCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public class MarkContactReadCommandHandler : IRequestHandler<MarkContactReadCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public MarkContactReadCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(MarkContactReadCommand request, CancellationToken cancellationToken)
    {
        var message = await _unitOfWork.ContactMessages.GetByIdAsync(request.Id, cancellationToken);
        if (message is null)
        {
            return Result.Failure("Không tìm thấy tin nhắn liên hệ.");
        }

        if (!message.IsRead)
        {
            message.IsRead = true;
            message.ReadAt = DateTime.UtcNow;
            _unitOfWork.ContactMessages.Update(message);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return Result.Success();
    }
}
