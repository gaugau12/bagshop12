using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ShopBags.Models;

namespace ShopBags
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // MVC
            builder.Services.AddControllersWithViews();

            // EF Core
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Cookie Authentication
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(o =>
                {
                    o.LoginPath = "/Account/Login";
                    o.LogoutPath = "/Account/Logout";
                    o.AccessDeniedPath = "/Account/Login";
                    o.ExpireTimeSpan = TimeSpan.FromDays(14);
                    o.SlidingExpiration = true;
                });

            // Session (gi? hàng)
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.Cookie.Name = ".BagShop.Session";
                options.IdleTimeout = TimeSpan.FromHours(2);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            var app = builder.Build();

            // Pipeline
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseSession();          // b?t Session
            app.UseAuthentication();   // ??ng nh?p
            app.UseAuthorization();    // phân quy?n

            // Route m?c ??nh (route ??p /san-pham/{id}/{slug?} n?m ? attribute trong ProductsController)
            // routes
            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");


            // Route m?c ??nh (user)
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            // Apply migrations & seed d? li?u
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                db.Database.Migrate();

                // Seed admin
                if (!db.Users.Any(u => u.Role == UserRole.Admin))
                {
                    var hasher = new PasswordHasher<AppUser>();
                    var admin = new AppUser
                    {
                        Username = "admin",
                        Email = "admin@bagshop.local",
                        Role = UserRole.Admin
                    };
                    admin.PasswordHash = hasher.HashPassword(admin, "Admin@123");
                    db.Users.Add(admin);
                }

                // Seed s?n ph?m m?u ?? trang /Products có d? li?u
                if (!db.Products.Any())
                {
                    db.Products.AddRange(
                        new Product
                        {
                            Name = "Túi Tote Canvas",
                            Description = "T?i gi?n – b?n b? – d? ph?i ??.",
                            Price = 350000,
                            ImageUrl = "/images/tote.png"
                        },
                        new Product
                        {
                            Name = "Túi ?eo Chéo Mini",
                            Description = "Nh? g?n – ti?n l?i khi ?i ch?i.",
                            Price = 280000,
                            ImageUrl = "/images/cross.png"
                        },
                        new Product
                        {
                            Name = "Balo Laptop 15.6”",
                            Description = "Nhi?u ng?n – ch?ng s?c – th?i trang.",
                            Price = 550000,
                            ImageUrl = "/images/backpack.png"
                        }
                    );
                }

                db.SaveChanges();
            }

            app.Run();
        }
    }
}
