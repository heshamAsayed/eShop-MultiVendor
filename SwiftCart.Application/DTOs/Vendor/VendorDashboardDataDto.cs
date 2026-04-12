namespace SwiftCart.Application.DTOs.Vendor
{
    public class VendorDashboardDataDto
    {
        public string StoreName { get; set; } = string.Empty;
        public DateTime JoinedAt { get; set; }
        public List<VendorProductRowDto> Products { get; set; } = new();
        public VendorProductStatsDto ProductStats { get; set; } = new();
        public List<VendorOrderSummaryDto> Orders { get; set; } = new();
        public VendorOrderStatsDto OrderStats { get; set; } = new();
    }
}
