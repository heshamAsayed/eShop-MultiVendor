namespace SwiftCart.Models.Vendor
{
    public class VendorProductStatsModel
    {
        public int TotalSoldUnits { get; set; }
        public int TotalReturnsUnits { get; set; }
        public VendorProductRankModel? MostSold { get; set; }
        public VendorProductRankModel? LeastSold { get; set; }
        public VendorProductRankModel? MostReturned { get; set; }
        public VendorProductRankModel? LeastReturned { get; set; }
    }
}
