namespace SwiftCart.Application.DTOs.Vendor
{
    public class VendorOrderLineDto
    {
        public string ProductId { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}
