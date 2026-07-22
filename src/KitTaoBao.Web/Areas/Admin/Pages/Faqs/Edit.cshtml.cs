using System.ComponentModel.DataAnnotations;
using KitTaoBao.Application.Features.Faqs.Commands;
using KitTaoBao.Application.Features.Faqs.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Areas.Admin.Pages.Faqs;

public class EditModel : PageModel
{
    private readonly ISender _sender;

    public EditModel(ISender sender)
    {
        _sender = sender;
    }

    [BindProperty]
    public Guid Id { get; set; }

    [BindProperty]
    [Required(ErrorMessage = "Vui lòng nhập câu hỏi.")]
    public string Question { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Vui lòng nhập câu trả lời.")]
    public string Answer { get; set; } = string.Empty;

    [BindProperty]
    public int SortOrder { get; set; }

    [BindProperty]
    public bool IsActive { get; set; }

    public List<string> Errors { get; private set; } = new();

    public async Task<IActionResult> OnGetAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetFaqByIdQuery(id), cancellationToken);
        if (result.IsFailure || result.Value is null)
        {
            return NotFound();
        }

        ViewData["Title"] = "Sửa câu hỏi";
        var faq = result.Value;
        Id = faq.Id;
        Question = faq.Question;
        Answer = faq.Answer;
        SortOrder = faq.SortOrder;
        IsActive = faq.IsActive;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Sửa câu hỏi";
        if (!ModelState.IsValid)
        {
            Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            return Page();
        }

        var dto = new KitTaoBao.Application.DTOs.Faq.UpdateFaqDto
        {
            Id = Id,
            Question = Question.Trim(),
            Answer = Answer.Trim(),
            SortOrder = SortOrder,
            IsActive = IsActive
        };

        var result = await _sender.Send(new UpdateFaqCommand(dto), cancellationToken);
        if (result.IsFailure)
        {
            Errors = result.Errors.ToList();
            return Page();
        }

        TempData["ToastSuccess"] = "Đã cập nhật câu hỏi.";
        return RedirectToPage("/Faqs/Index", new { area = "Admin" });
    }
}
