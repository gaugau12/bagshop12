using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopBags.Models;
using ShopBags.ViewModels;

public class HomeController : Controller
{
    private readonly AppDbContext _db;
    public HomeController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var vm = new HomeVm
        {
            TotalProducts = await _db.Products.CountAsync(),
            // nổi bật: 3 sản phẩm mới nhất
            Featured = await _db.Products.OrderByDescending(p => p.Id).Take(3).ToListAsync()
        };
        return View(vm);
    }
}
