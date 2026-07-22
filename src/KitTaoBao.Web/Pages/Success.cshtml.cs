using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Pages;

public class SuccessModel : PageModel
{
    public string? OrderNumber { get; private set; }

    public void OnGet(string? orderNumber)
    {
        OrderNumber = orderNumber;
    }
}
