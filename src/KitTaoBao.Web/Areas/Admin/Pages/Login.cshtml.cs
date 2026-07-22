using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using KitTaoBao.Application.DTOs.Admin;
using KitTaoBao.Application.Features.Auth.Commands;
using KitTaoBao.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Areas.Admin.Pages;

[AllowAnonymous]
public class LoginModel : PageModel
{
    private readonly ISender _sender;

    public LoginModel(ISender sender)
    {
        _sender = sender;
    }

    [BindProperty]
    [Required(ErrorMessage = "Vui lòng nhập email.")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    public string Email { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    public string Password { get; set; } = string.Empty;

    [BindProperty]
    public bool RememberMe { get; set; }

    public string? ErrorMessage { get; private set; }

    public IActionResult OnGet(string? returnUrl)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToPage("/Index", new { area = "Admin" });
        }

        ViewData["Title"] = "Đăng nhập quản trị";
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl, CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Đăng nhập quản trị";

        if (!ModelState.IsValid)
        {
            ErrorMessage = "Vui lòng kiểm tra lại thông tin đăng nhập.";
            return Page();
        }

        var dto = new AdminLoginDto { Email = Email.Trim(), Password = Password };
        var result = await _sender.Send(new AdminLoginCommand(dto), cancellationToken);

        if (result.IsFailure || result.Value is null)
        {
            ErrorMessage = result.Error ?? "Email hoặc mật khẩu không đúng.";
            return Page();
        }

        var admin = result.Value;
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, admin.Id.ToString()),
            new(AppConstants.ClaimTypes.AdminUserId, admin.Id.ToString()),
            new(ClaimTypes.Email, admin.Email),
            new(ClaimTypes.Name, admin.Email),
            new(AppConstants.ClaimTypes.FullName, admin.FullName)
        };

        var identity = new ClaimsIdentity(claims, "AdminCookies");
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync("AdminCookies", principal, new AuthenticationProperties
        {
            IsPersistent = RememberMe,
            ExpiresUtc = RememberMe ? DateTimeOffset.UtcNow.AddDays(7) : null
        });

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToPage("/Index", new { area = "Admin" });
    }
}
