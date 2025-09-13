using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopBags.Models;
using System.Text.RegularExpressions;

public class ProductsController : Controller
{
    private readonly AppDbContext _db;
    public ProductsController(AppDbContext db) => _db = db;

    // /Products
    public async Task<IActionResult> Index()
        => View(await _db.Products.OrderByDescending(p => p.Id).ToListAsync());

    // Route đẹp: /san-pham/{id}/{slug?}
    [HttpGet("san-pham/{id:int}/{slug?}", Name = "product-detail")]
    // Route mặc định: /Products/Details/{id}
    [HttpGet("/Products/Details/{id:int}")]
    public async Task<IActionResult> Details(int id, string? slug)
    {
        var p = await _db.Products.FirstOrDefaultAsync(x => x.Id == id);
        if (p == null) return NotFound();

        var rightSlug = ToSlug(p.Name);
        // Nếu gọi theo /Products/Details/{id} sẽ không có slug -> bỏ qua redirect
        if (!string.IsNullOrEmpty(slug) &&
            !string.Equals(slug, rightSlug, StringComparison.OrdinalIgnoreCase))
        {
            return RedirectToRoute("product-detail", new { id, slug = rightSlug });
        }

        return View(p);
    }

    private static string ToSlug(string s)
    {
        if (string.IsNullOrWhiteSpace(s)) return "";
        s = s.ToLowerInvariant();
        s = Regex.Replace(s, @"\s+", "-");
        s = Regex.Replace(s, @"[^a-z0-9\-]", "");
        s = Regex.Replace(s, @"\-{2,}", "-").Trim('-');
        return s;
    }
}
