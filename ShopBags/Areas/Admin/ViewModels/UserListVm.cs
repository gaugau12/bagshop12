namespace ShopBags.Areas.Admin.ViewModels
{
    public class UserListVm
    {
        public IEnumerable<ShopBags.Models.AppUser> Items { get; set; }
            = Enumerable.Empty<ShopBags.Models.AppUser>();

        public int Page { get; set; }
        public int TotalPages { get; set; }
        public string? Query { get; set; }
    }
}
