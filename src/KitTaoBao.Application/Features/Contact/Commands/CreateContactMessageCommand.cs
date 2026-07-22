using FluentValidation;
using KitTaoBao.Application.DTOs.Contact;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Entities;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Contact.Commands;

public record CreateContactMessageCommand(CreateContactMessageDto Dto) : IRequest<Result<Guid>>;

public class CreateContactMessageCommandValidator : AbstractValidator<CreateContactMessageCommand>
{
    public CreateContactMessageCommandValidator()
    {
        RuleFor(x => x.Dto.Name).NotEmpty().WithMessage("Vui lòng nhập họ tên.").MaximumLength(255);
        RuleFor(x => x.Dto.Email).NotEmpty().EmailAddress().WithMessage("Email không hợp lệ.");
        RuleFor(x => x.Dto.Subject).NotEmpty().WithMessage("Vui lòng nhập chủ đề.").MaximumLength(255);
        RuleFor(x => x.Dto.Message).NotEmpty().WithMessage("Vui lòng nhập nội dung tin nhắn.");
    }
}

public class CreateContactMessageCommandHandler : IRequestHandler<CreateContactMessageCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateContactMessageCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateContactMessageCommand request, CancellationToken cancellationToken)
    {
        var message = new ContactMessage
        {
            Name = request.Dto.Name,
            Email = request.Dto.Email,
            Phone = request.Dto.Phone,
            Subject = request.Dto.Subject,
            Message = request.Dto.Message
        };

        await _unitOfWork.ContactMessages.AddAsync(message, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(message.Id);
    }
}
