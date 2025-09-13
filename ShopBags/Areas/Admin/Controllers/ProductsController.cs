using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopBags.Models;

namespace ShopBags.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProductsController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public ProductsController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        // GET: /Admin/Products
        public async Task<IActionResult> Index()
        {
            var items = await _db.Products
                .OrderByDescending(p => p.Id)
                .ToListAsync();
            return View(items);
        }

        // GET: /Admin/Products/Create
        public IActionResult Create() => View(new Product());

        // POST: /Admin/Products/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product model, IFormFile? image)
        {
            if (!ModelState.IsValid) return View(model);

            if (image != null && image.Length > 0)
                model.ImageUrl = await SaveImageAsync(image, model.Name);

            _db.Products.Add(model);
            await _db.SaveChangesAsync();
            TempData["msg"] = "Đã thêm sản phẩm.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Admin/Products/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var p = await _db.Products.FindAsync(id);
            if (p == null) return NotFound();
            return View(p);
        }

        // POST: /Admin/Products/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product model, IFormFile? image)
        {
            var p = await _db.Products.FindAsync(id);
            if (p == null) return NotFound();

            if (!ModelState.IsValid) return View(model);

            p.Name = model.Name;
            p.Description = model.Description;
            p.Price = model.Price;
            p.Stock = model.Stock;

            if (image != null && image.Length > 0)
            {
                // Xoá ảnh cũ nếu có
                if (!string.IsNullOrWhiteSpace(p.ImageUrl))
                {
                    var oldPath = Path.Combine(_env.WebRootPath, p.ImageUrl.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString()));
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }
                p.ImageUrl = await SaveImageAsync(image, model.Name);
            }

            await _db.SaveChangesAsync();
            TempData["msg"] = "Đã cập nhật sản phẩm.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Admin/Products/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var p = await _db.Products.FindAsync(id);
            if (p == null) return NotFound();
            return View(p);
        }

        // POST: /Admin/Products/Delete/5
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var p = await _db.Products.FindAsync(id);
            if (p == null) return NotFound();

            if (!string.IsNullOrWhiteSpace(p.ImageUrl))
            {
                var path = Path.Combine(_env.WebRootPath, p.ImageUrl.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString()));
                if (System.IO.File.Exists(path))
                    System.IO.File.Delete(path);
            }

            _db.Products.Remove(p);
            await _db.SaveChangesAsync();
            TempData["msg"] = "Đã xoá sản phẩm.";
            return RedirectToAction(nameof(Index));
        }

        // ===== helper =====
        private async Task<string> SaveImageAsync(IFormFile file, string name)
        {
            string Slug(string s)
            {
                s = (s ?? "").ToLowerInvariant();
                s = System.Text.RegularExpressions.Regex.Replace(s, @"\s+", "-");
                s = System.Text.RegularExpressions.Regex.Replace(s, @"[^a-z0-9\-]", "");
                s = System.Text.RegularExpressions.Regex.Replace(s, @"\-{2,}", "-").Trim('-');
                return s;
            }

            var uploads = Path.Combine(_env.WebRootPath, "uploads", "products");
            Directory.CreateDirectory(uploads);

            var ext = Path.GetExtension(file.FileName);
            var fileName = $"{Slug(name)}-{Guid.NewGuid():N}{ext}";
            var fullPath = Path.Combine(uploads, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
                await file.CopyToAsync(stream);

            // đường dẫn public
            return $"/uploads/products/{fileName}";
        }
    }
}
