using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopBags.Models;
using ShopBags.Helpers;
using ShopBags.ViewModels;

namespace ShopBags.Controllers
{
    public class CartController : Controller
    {
        private const string CART_KEY = "CART";
        private readonly AppDbContext _db;
        public CartController(AppDbContext db) => _db = db;

        // ========== GIỎ HÀNG ==========
        [HttpGet]
        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObject<List<CartItem>>(CART_KEY) ?? new List<CartItem>();
            return View(cart);
        }

        // Thêm vào giỏ -> luôn chuyển về trang Giỏ hàng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int id, int qty = 1)
        {
            var p = await _db.Products.FirstOrDefaultAsync(x => x.Id == id);
            if (p == null) return NotFound();

            var cart = HttpContext.Session.GetObject<List<CartItem>>(CART_KEY) ?? new List<CartItem>();
            var line = cart.FirstOrDefault(x => x.ProductId == id);

            if (line == null)
            {
                cart.Add(new CartItem
                {
                    ProductId = p.Id,
                    Name = p.Name,
                    ImageUrl = string.IsNullOrWhiteSpace(p.ImageUrl) ? "/images/tote.png" : p.ImageUrl,
                    Price = p.Price,
                    Quantity = Math.Max(1, qty)
                });
            }
            else
            {
                line.Quantity += Math.Max(1, qty);
            }

            HttpContext.Session.SetObject(CART_KEY, cart);
            TempData["msg"] = $"Đã thêm \"{p.Name}\" vào giỏ hàng.";
            return RedirectToAction(nameof(Index));
        }

        // Cập nhật số lượng (AJAX) -> trả tổng dòng & tổng giỏ
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateQty(int id, int qty)
        {
            qty = Math.Max(1, qty);

            var cart = HttpContext.Session.GetObject<List<CartItem>>(CART_KEY) ?? new List<CartItem>();
            var line = cart.FirstOrDefault(x => x.ProductId == id);
            if (line == null)
                return Json(new { ok = false, msg = "Không tìm thấy sản phẩm trong giỏ." });

            line.Quantity = qty;
            HttpContext.Session.SetObject(CART_KEY, cart);

            decimal lineTotal = line.Price * line.Quantity;
            decimal cartTotal = cart.Sum(x => x.Price * x.Quantity);

            return Json(new { ok = true, lineTotal, cartTotal });
        }

        // Xoá 1 dòng khỏi giỏ (AJAX nếu gọi bằng fetch; nếu không thì redirect)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int id)
        {
            var cart = HttpContext.Session.GetObject<List<CartItem>>(CART_KEY) ?? new List<CartItem>();
            var line = cart.FirstOrDefault(x => x.ProductId == id);

            if (line != null)
            {
                cart.Remove(line);
                HttpContext.Session.SetObject(CART_KEY, cart);
            }

            decimal cartTotal = cart.Sum(x => x.Price * x.Quantity);

            // AJAX -> trả JSON để client xoá dòng & cập nhật tổng
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return Json(new { ok = true, cartTotal });

            // Không phải AJAX -> quay lại trang giỏ
            TempData["msg"] = line != null ? $"Đã xoá \"{line!.Name}\" khỏi giỏ." : "Không tìm thấy sản phẩm.";
            return RedirectToAction(nameof(Index));
        }

        // ========== CHECKOUT ==========
        [HttpGet]
        public IActionResult Checkout()
        {
            var cart = HttpContext.Session.GetObject<List<CartItem>>(CART_KEY) ?? new List<CartItem>();
            if (!cart.Any())
            {
                TempData["msg"] = "Giỏ hàng trống.";
                return RedirectToAction(nameof(Index));
            }

            var vm = new CheckoutVm
            {
                Items = cart
                // Có thể gợi ý sẵn tên/điện thoại/địa chỉ nếu bạn lưu ở hồ sơ người dùng
            };
            return View(vm);
        }

        // Đặt hàng: Lưu Order + OrderItems vào DB, trừ kho (nếu có), xoá giỏ
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(CheckoutVm vm)
        {
            var cart = HttpContext.Session.GetObject<List<CartItem>>(CART_KEY) ?? new List<CartItem>();
            if (!cart.Any())
            {
                TempData["msg"] = "Giỏ hàng trống.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                vm.Items = cart;
                return View("Checkout", vm);
            }

            var order = new Order
            {
                CustomerName = vm.CustomerName,
                Phone = vm.Phone,
                Address = vm.Address,
                Note = vm.Note,
                CreatedAt = DateTime.UtcNow,
                Status = OrderStatus.Pending
            };

            // nếu người dùng đã đăng nhập, ghi UserId
            if (User.Identity?.IsAuthenticated == true)
            {
                var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (int.TryParse(idStr, out var uid)) order.UserId = uid;
            }

            foreach (var line in cart)
            {
                order.Items.Add(new OrderItem
                {
                    ProductId = line.ProductId,
                    ProductName = line.Name,
                    ImageUrl = line.ImageUrl,
                    Price = line.Price,
                    Quantity = line.Quantity
                });

                // Trừ kho (tuỳ chọn)
                var p = await _db.Products.FirstOrDefaultAsync(x => x.Id == line.ProductId);
                if (p != null && p.Stock > 0)
                    p.Stock = Math.Max(0, p.Stock - line.Quantity);
            }

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();

            HttpContext.Session.Remove(CART_KEY);
            TempData["msg"] = $"Đặt hàng thành công! Mã đơn: #{order.Id}";
            return RedirectToAction(nameof(Index));
        }
    }
}
