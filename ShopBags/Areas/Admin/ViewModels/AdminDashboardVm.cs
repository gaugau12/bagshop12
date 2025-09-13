namespace ShopBags.Areas.Admin.ViewModels
{
    using ShopBags.Models;
    public class AdminDashboardVm
    {
        // Cards
        public int TotalProducts { get; set; }
        public int OutOfStock { get; set; }
        public int LowStock { get; set; }
        public int TotalUsers { get; set; }
        public int Admins { get; set; }
        public int Customers { get; set; }

        // Lists
        public List<Product> NewestProducts { get; set; } = new();
        public List<Product> LowStockProducts { get; set; } = new();

        public List<UserBrief> LatestUsers { get; set; } = new();
        public class UserBrief
        {
            public int Id { get; set; }
            public string Username { get; set; } = "";
            public string? Email { get; set; }
        }
    }
}
