using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Pages;

public class TermsModel : PageModel
{
    public void OnGet()
    {
        ViewData["Title"] = "Điều khoản dịch vụ";
        ViewData["MetaDescription"] = "Điều khoản dịch vụ đặt hàng, thanh toán và vận chuyển tại KitTaoBao.";
    }
}
