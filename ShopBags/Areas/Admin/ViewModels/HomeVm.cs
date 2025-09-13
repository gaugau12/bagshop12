using ShopBags.Models;
using System.Collections.Generic;

namespace ShopBags.ViewModels
{
    public class HomeVm
    {
        public int TotalProducts { get; set; }
        public List<Product> Featured { get; set; } = new();
    }
}
