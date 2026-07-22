using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Pages.About;

public class IndexModel : PageModel
{
    public void OnGet()
    {
        ViewData["Title"] = "Giới thiệu";
        ViewData["MetaDescription"] = "KitTaoBao — dịch vụ order Taobao cao cấp, minh bạch, đặt cọc 50%, giao hàng toàn quốc.";
    }
}
