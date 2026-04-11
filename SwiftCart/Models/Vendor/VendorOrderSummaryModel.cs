namespace SwiftCart.Models.Vendor
{
    public class VendorOrderSummaryModel
    {
        public string Id { get; set; } = string.Empty;
        public string OrderNumber { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public List<VendorOrderLineModel> VendorLines { get; set; } = new();
    }
}
