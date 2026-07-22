using System.ComponentModel.DataAnnotations;
using KitTaoBao.Application.DTOs.Faq;
using KitTaoBao.Application.Features.Faqs.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Areas.Admin.Pages.Faqs;

public class CreateModel : PageModel
{
    private readonly ISender _sender;

    public CreateModel(ISender sender)
    {
        _sender = sender;
    }

    [BindProperty]
    [Required(ErrorMessage = "Vui lòng nhập câu hỏi.")]
    public string Question { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Vui lòng nhập câu trả lời.")]
    public string Answer { get; set; } = string.Empty;

    [BindProperty]
    public int SortOrder { get; set; }

    [BindProperty]
    public bool IsActive { get; set; } = true;

    public List<string> Errors { get; private set; } = new();

    public void OnGet()
    {
        ViewData["Title"] = "Thêm câu hỏi";
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Thêm câu hỏi";
        if (!ModelState.IsValid)
        {
            Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            return Page();
        }

        var dto = new CreateFaqDto
        {
            Question = Question.Trim(),
            Answer = Answer.Trim(),
            SortOrder = SortOrder,
            IsActive = IsActive
        };

        var result = await _sender.Send(new CreateFaqCommand(dto), cancellationToken);
        if (result.IsFailure)
        {
            Errors = result.Errors.ToList();
            return Page();
        }

        TempData["ToastSuccess"] = "Đã thêm câu hỏi mới.";
        return RedirectToPage("/Faqs/Index", new { area = "Admin" });
    }
}
