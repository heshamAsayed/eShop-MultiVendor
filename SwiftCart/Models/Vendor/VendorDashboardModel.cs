namespace SwiftCart.Models.Vendor
{
    public class VendorDashboardModel
    {
        public string StoreName { get; set; } = string.Empty;
        public DateTime JoinedAt { get; set; }

        public List<VendorProductRowModel> Products { get; set; } = new();
        public VendorProductStatsModel ProductStats { get; set; } = new();
        public List<VendorOrderSummaryModel> Orders { get; set; } = new();
        public VendorOrderStatsModel OrderStats { get; set; } = new();
    }
}
