namespace ShopBags.Models
{
    public enum OrderStatus
    {
        Pending = 0,      // Chờ duyệt
        Confirmed = 1,    // Đã xác nhận
        Shipping = 2,     // Đang giao
        Completed = 3,    // Hoàn tất
        Cancelled = 4     // Huỷ
    }
}
