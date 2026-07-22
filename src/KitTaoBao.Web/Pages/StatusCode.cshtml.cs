using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Pages;

[IgnoreAntiforgeryToken]
public class StatusCodeModel : PageModel
{
    public int Code { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string Message { get; private set; } = string.Empty;

    public void OnGet(int code)
    {
        Code = code;
        HttpContext.Response.StatusCode = code;

        (Title, Message) = code switch
        {
            404 => ("Không tìm thấy trang", "Trang bạn tìm không tồn tại hoặc đã được di chuyển."),
            403 => ("Truy cập bị từ chối", "Bạn không có quyền truy cập vào trang này."),
            500 => ("Lỗi hệ thống", "Đã có lỗi xảy ra phía máy chủ. Vui lòng thử lại sau."),
            503 => ("Dịch vụ tạm ngưng", "Hệ thống đang được bảo trì. Vui lòng quay lại sau."),
            _ => ("Đã có lỗi xảy ra", "Vui lòng thử lại hoặc quay về trang chủ.")
        };

        ViewData["Title"] = Title;
    }
}
