using KitTaoBao.Application.DTOs.Cart;
using KitTaoBao.Application.DTOs.Orders;
using KitTaoBao.Application.Features.Orders.Commands;
using KitTaoBao.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace KitTaoBao.Web.Pages.Checkout;

public class IndexModel : PageModel
{
    private readonly ISender _sender;
    private readonly ICartService _cartService;

    public IndexModel(ISender sender, ICartService cartService)
    {
        _sender = sender;
        _cartService = cartService;
    }

    public CartDto Cart { get; private set; } = new();

    public List<string> Errors { get; private set; } = new();

    [BindProperty]
    [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
    public string FullName { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    public string PhoneNumber { get; set; } = string.Empty;

    [BindProperty]
    public string? Email { get; set; }

    [BindProperty]
    [Required(ErrorMessage = "Vui lòng nhập tỉnh/thành phố.")]
    public string Province { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Vui lòng nhập quận/huyện.")]
    public string District { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Vui lòng nhập phường/xã.")]
    public string Ward { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Vui lòng nhập địa chỉ chi tiết.")]
    public string DetailedAddress { get; set; } = string.Empty;

    [BindProperty]
    public string? Note { get; set; }

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        Cart = await _cartService.GetCartAsync(cancellationToken);
        if (Cart.Items.Count == 0)
        {
            return RedirectToPage("/Cart/Index");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        Cart = await _cartService.GetCartAsync(cancellationToken);
        if (Cart.Items.Count == 0)
        {
            return RedirectToPage("/Cart/Index");
        }

        if (!ModelState.IsValid)
        {
            Errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            return Page();
        }

        var dto = new CreateOrderDto
        {
            Customer = new CheckoutCustomerDto
            {
                FullName = FullName.Trim(),
                PhoneNumber = PhoneNumber.Trim(),
                Email = string.IsNullOrWhiteSpace(Email) ? null : Email.Trim(),
                Province = Province.Trim(),
                District = District.Trim(),
                Ward = Ward.Trim(),
                DetailedAddress = DetailedAddress.Trim()
            },
            Items = Cart.Items
                .Select(i => new CreateOrderItemDto { ProductId = i.ProductId, Quantity = i.Quantity })
                .ToList(),
            Note = string.IsNullOrWhiteSpace(Note) ? null : Note.Trim()
        };

        var result = await _sender.Send(new CreateOrderCommand(dto), cancellationToken);
        if (result.IsFailure || result.Value is null)
        {
            Errors = result.Errors.ToList();
            return Page();
        }

        HttpContext.Session.SetString($"order-access:{result.Value.OrderNumber}", result.Value.Id.ToString());
        await _cartService.ClearAsync(cancellationToken);

        return RedirectToPage("/Checkout/Payment", new { orderNumber = result.Value.OrderNumber });
    }
}
