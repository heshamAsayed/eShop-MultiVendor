namespace SwiftCart.Application.DTOs.Vendor
{
    public class VendorProductStatsDto
    {
        public int TotalSoldUnits { get; set; }
        public int TotalReturnsUnits { get; set; }
        public VendorProductRankDto? MostSold { get; set; }
        public VendorProductRankDto? LeastSold { get; set; }
        public VendorProductRankDto? MostReturned { get; set; }
        public VendorProductRankDto? LeastReturned { get; set; }
    }
}
