using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using ShopBags.Models;
using ShopBags.ViewModels;

namespace ShopBags.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IPasswordHasher<AppUser> _hasher = new PasswordHasher<AppUser>();

        public AccountController(AppDbContext db) { _db = db; }

        /* ---------- Register (Customer) ---------- */
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register() => View(new RegisterVm());

        [HttpPost, ValidateAntiForgeryToken]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegisterVm vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var username = vm.Username.Trim();
            var email = vm.Email.Trim();

            if (await _db.Users.AnyAsync(u => u.Username == username))
                ModelState.AddModelError(nameof(vm.Username), "Username đã tồn tại.");
            if (await _db.Users.AnyAsync(u => u.Email == email))
                ModelState.AddModelError(nameof(vm.Email), "Email đã được sử dụng.");

            if (!ModelState.IsValid) return View(vm);

            var user = new AppUser
            {
                Username = username,
                Email = email,
                Role = UserRole.Customer   // user thường
            };
            user.PasswordHash = _hasher.HashPassword(user, vm.Password);

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            await SignInAsync(user, rememberMe: false);
            return RedirectToAction("Index", "Home");
        }

        /* ---------- Login (Customer/Admin) ---------- */
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
            => View(new LoginVm { ReturnUrl = returnUrl });

        [HttpPost, ValidateAntiForgeryToken]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginVm vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var input = vm.UsernameOrEmail?.Trim() ?? string.Empty;

            var user = await _db.Users
                .FirstOrDefaultAsync(u => u.Username == input || u.Email == input);

            if (user == null ||
                _hasher.VerifyHashedPassword(user, user.PasswordHash, vm.Password) != PasswordVerificationResult.Success)
            {
                ModelState.AddModelError(string.Empty, "Sai tài khoản hoặc mật khẩu");
                return View(vm);
            }

            await SignInAsync(user, vm.RememberMe);

            // Ưu tiên ReturnUrl nếu là URL nội bộ hợp lệ
            if (!string.IsNullOrWhiteSpace(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl))
                return Redirect(vm.ReturnUrl);

            // Không có ReturnUrl: Admin vào khu vực Admin, khách về Home
            if (user.Role == UserRole.Admin)
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });

            return RedirectToAction("Index", "Home");
        }

        /* ---------- Logout ---------- */
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home"); // về trang chủ
        }

        /* ---------- Helper: tạo cookie + claims ---------- */
        private async Task SignInAsync(AppUser user, bool rememberMe)
        {
            // Role claim phải đúng chuỗi "Admin"/"Customer" để [Authorize(Roles="Admin")] hoạt động
            var roleName = user.Role.ToString();

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
                new Claim(ClaimTypes.Role, roleName)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties { IsPersistent = rememberMe });
        }
    }
}
