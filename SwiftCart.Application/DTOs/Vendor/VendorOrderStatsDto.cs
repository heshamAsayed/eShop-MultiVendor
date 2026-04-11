namespace SwiftCart.Application.DTOs.Vendor
{
    public class VendorOrderStatsDto
    {
        public int OrdersTodayCount { get; set; }
        public int CancelledOrdersCount { get; set; }
        public List<VendorActiveOrderProductDto> ProductsWithActiveOrders { get; set; } = new();
    }
}
