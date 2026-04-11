namespace SwiftCart.Application.DTOs.Vendor
{
    public class VendorActiveOrderProductDto
    {
        public string ProductId { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int ActiveOrderCount { get; set; }
    }
}
