using KitTaoBao.Application.DTOs.Cart;
using KitTaoBao.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Pages.Cart;

public class IndexModel : PageModel
{
    private readonly ICartService _cartService;

    public IndexModel(ICartService cartService)
    {
        _cartService = cartService;
    }

    public CartDto Cart { get; private set; } = new();

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Cart = await _cartService.GetCartAsync(cancellationToken);
    }

    public async Task<IActionResult> OnPostAddAsync([FromBody] AddToCartRequest request, CancellationToken cancellationToken)
    {
        if (request is null || request.ProductId == Guid.Empty)
        {
            return BadRequest(new { message = "Sản phẩm không hợp lệ." });
        }

        try
        {
            var cart = await _cartService.AddItemAsync(
                request.ProductId,
                request.Quantity <= 0 ? 1 : request.Quantity,
                cancellationToken);

            return new JsonResult(new { itemCount = cart.ItemCount });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    public async Task<IActionResult> OnPostUpdateAsync(Guid productId, int quantity, CancellationToken cancellationToken)
    {
        await _cartService.UpdateQuantityAsync(productId, quantity, cancellationToken);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostRemoveAsync(Guid productId, CancellationToken cancellationToken)
    {
        await _cartService.RemoveItemAsync(productId, cancellationToken);
        TempData["Success"] = "Đã xóa sản phẩm khỏi giỏ hàng.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostClearAsync(CancellationToken cancellationToken)
    {
        await _cartService.ClearAsync(cancellationToken);
        return RedirectToPage();
    }

    public record AddToCartRequest(Guid ProductId, int Quantity);
}
