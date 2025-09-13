using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopBags.Areas.Admin.ViewModels;
using ShopBags.Models;

namespace ShopBags.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _db;
        public DashboardController(AppDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var vm = new AdminDashboardVm
            {
                TotalProducts = await _db.Products.CountAsync(),
                OutOfStock = await _db.Products.CountAsync(p => p.Stock <= 0),
                LowStock = await _db.Products.CountAsync(p => p.Stock > 0 && p.Stock <= 5),
                TotalUsers = await _db.Users.CountAsync(),
                Admins = await _db.Users.CountAsync(u => u.Role == UserRole.Admin),
                Customers = await _db.Users.CountAsync(u => u.Role == UserRole.Customer),

                NewestProducts = await _db.Products
                    .OrderByDescending(p => p.Id).Take(6).ToListAsync(),

                LowStockProducts = await _db.Products
                    .Where(p => p.Stock <= 5).OrderBy(p => p.Stock).Take(8).ToListAsync(),

                LatestUsers = await _db.Users
                    .OrderByDescending(u => u.Id).Take(6)
                    .Select(u => new AdminDashboardVm.UserBrief
                    {
                        Id = u.Id,
                        Username = u.Username,
                        Email = u.Email
                    }).ToListAsync()
            };

            return View(vm);
        }
    }
}
