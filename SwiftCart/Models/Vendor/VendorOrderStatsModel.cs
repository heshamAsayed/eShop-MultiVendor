namespace SwiftCart.Models.Vendor
{
    public class VendorOrderStatsModel
    {
        public int OrdersTodayCount { get; set; }
        public int CancelledOrdersCount { get; set; }
        public List<VendorActiveOrderProductModel> ProductsWithActiveOrders { get; set; } = new();
    }
}
