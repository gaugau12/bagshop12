using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopBags.Models;

namespace ShopBags.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class OrdersController : Controller
    {
        private readonly AppDbContext _db;
        public OrdersController(AppDbContext db) => _db = db;

        // GET: /Admin/Orders
        public async Task<IActionResult> Index()
        {
            var data = await _db.Orders
                .OrderByDescending(o => o.Id)
                .Select(o => new
                {
                    o.Id,
                    o.CustomerName,
                    o.Phone,
                    o.CreatedAt,
                    o.Status,
                    Total = o.Items.Sum(i => i.Price * i.Quantity),
                    Count = o.Items.Sum(i => i.Quantity)
                })
                .ToListAsync();

            // dùng dynamic -> đưa sang ViewModel nhẹ nhàng
            ViewBag.Items = data;
            return View();
        }

        // GET: /Admin/Orders/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var o = await _db.Orders
                .Include(x => x.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (o == null) return NotFound();
            return View(o);
        }

        // POST: /Admin/Orders/UpdateStatus
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, OrderStatus status)
        {
            var o = await _db.Orders.FirstOrDefaultAsync(x => x.Id == id);
            if (o == null) return NotFound();

            o.Status = status;
            await _db.SaveChangesAsync();
            TempData["msg"] = $"Đã cập nhật trạng thái đơn #{o.Id} -> {status}.";
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
