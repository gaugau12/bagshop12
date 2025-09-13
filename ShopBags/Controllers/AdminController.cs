using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ShopBags.Controllers
{
    [Authorize(Roles = "Admin")]   // chỉ cho user có role = Admin vào
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();  // sau này bạn tạo view Admin/Index.cshtml
        }
    }
}
