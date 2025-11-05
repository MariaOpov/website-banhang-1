using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http; // <-- Thêm dòng này

namespace _FHS_Library_Management.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            // KIỂM TRA ĐÃ ĐĂNG NHẬP CHƯA
            if (HttpContext.Session.GetString("UserId") == null)
            {
                // Nếu chưa đăng nhập, chuyển về trang đăng nhập
                return RedirectToAction("Login", "Account");
            }

            // Nếu đã đăng nhập, hiển thị trang Index của User
            return View(); // Trả về Views/User/Index.cshtml
        }
    }
}