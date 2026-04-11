namespace SwiftCart.Application.DTOs.Vendor
{
    public class VendorOrderSummaryDto
    {
        public string Id { get; set; } = string.Empty;
        public string OrderNumber { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public List<VendorOrderLineDto> VendorLines { get; set; } = new();
    }
}
