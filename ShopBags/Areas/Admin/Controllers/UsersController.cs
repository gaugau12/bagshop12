using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopBags.Models;

namespace ShopBags.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly AppDbContext _db;
        public UsersController(AppDbContext db) => _db = db;

        // GET: /Admin/Users
        public async Task<IActionResult> Index(string? q, int page = 1, int pageSize = 20)
        {
            var usersQuery = _db.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                usersQuery = usersQuery.Where(u =>
                    u.Username.Contains(q) || u.Email.Contains(q));
            }

            var total = await usersQuery.CountAsync();
            var items = await usersQuery
                .OrderByDescending(u => u.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new UserRowVm
                {
                    Id = u.Id,
                    Username = u.Username,
                    Email = u.Email,
                    Role = u.Role.ToString(),
                    OrdersCount = _db.Orders.Where(o => o.UserId == u.Id).Count()
                })
                .ToListAsync();

            var vm = new UserListVm
            {
                Items = items,
                Query = q ?? "",
                Page = page,
                PageSize = pageSize,
                Total = total
            };
            return View(vm);
        }

        // GET: /Admin/Users/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var u = await _db.Users.FirstOrDefaultAsync(x => x.Id == id);
            if (u == null) return NotFound();

            // Lấy 10 đơn hàng gần nhất của user (nếu có)
            var orders = await _db.Orders
                .Where(o => o.UserId == u.Id)
                .OrderByDescending(o => o.CreatedAt)
                .Take(10)
                .Select(o => new UserOrderRowVm
                {
                    Id = o.Id,
                    CreatedAt = o.CreatedAt,
                    Status = o.Status.ToString(),
                    Total = o.Items.Sum(i => i.Price * i.Quantity)
                })
                .ToListAsync();

            var vm = new UserDetailsVm
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                Role = u.Role.ToString(),
                Orders = orders
            };
            return View(vm);
        }
    }

    // --------- ViewModels ----------
    public class UserRowVm
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public string Role { get; set; } = "";
        public int OrdersCount { get; set; }
    }

    public class UserListVm
    {
        public List<UserRowVm> Items { get; set; } = new();
        public string Query { get; set; } = "";
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int Total { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)Math.Max(0, Total) / Math.Max(1, PageSize));
    }

    public class UserDetailsVm
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public string Role { get; set; } = "";
        public List<UserOrderRowVm> Orders { get; set; } = new();
    }

    public class UserOrderRowVm
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; } = "";
        public decimal Total { get; set; }
    }
}
