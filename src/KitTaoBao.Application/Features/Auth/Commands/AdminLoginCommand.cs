using FluentValidation;
using KitTaoBao.Application.DTOs.Admin;
using KitTaoBao.Application.Interfaces;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Auth.Commands;

public record AdminLoginCommand(AdminLoginDto Dto) : IRequest<Result<AdminLoginResultDto>>;

public class AdminLoginCommandValidator : AbstractValidator<AdminLoginCommand>
{
    public AdminLoginCommandValidator()
    {
        RuleFor(x => x.Dto.Email).NotEmpty().EmailAddress().WithMessage("Email không hợp lệ.");
        RuleFor(x => x.Dto.Password).NotEmpty().WithMessage("Vui lòng nhập mật khẩu.");
    }
}

public class AdminLoginCommandHandler : IRequestHandler<AdminLoginCommand, Result<AdminLoginResultDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IAuditService _auditService;

    public AdminLoginCommandHandler(
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _auditService = auditService;
    }

    public async Task<Result<AdminLoginResultDto>> Handle(AdminLoginCommand request, CancellationToken cancellationToken)
    {
        var email = request.Dto.Email.Trim().ToLowerInvariant();
        var admins = await _unitOfWork.AdminUsers.FindAsync(a => a.Email.ToLower() == email, cancellationToken);
        var admin = admins.FirstOrDefault();

        if (admin is null || !admin.IsActive)
        {
            return Result.Failure<AdminLoginResultDto>("Email hoặc mật khẩu không đúng.");
        }

        if (!_passwordHasher.Verify(request.Dto.Password, admin.PasswordHash))
        {
            return Result.Failure<AdminLoginResultDto>("Email hoặc mật khẩu không đúng.");
        }

        admin.LastLoginAt = DateTime.UtcNow;
        _unitOfWork.AdminUsers.Update(admin);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(AuditAction.Login, "AdminUser", admin.Id, null, null, cancellationToken);

        var result = new AdminLoginResultDto
        {
            Id = admin.Id,
            Email = admin.Email,
            FullName = admin.FullName
        };

        return Result.Success(result);
    }
}
