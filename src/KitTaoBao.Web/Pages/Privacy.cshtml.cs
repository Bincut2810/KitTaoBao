using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Pages;

public class PrivacyModel : PageModel
{
    public void OnGet()
    {
        ViewData["Title"] = "Chính sách bảo mật";
        ViewData["MetaDescription"] = "Chính sách bảo mật thông tin khách hàng của KitTaoBao.";
    }
}
