using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Pages;

[IgnoreAntiforgeryToken]
public class MaintenanceModel : PageModel
{
    public void OnGet()
    {
        HttpContext.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
        ViewData["Title"] = "Đang bảo trì";
    }
}
