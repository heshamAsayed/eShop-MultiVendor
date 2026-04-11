namespace SwiftCart.Models.Vendor
{
    public class VendorActiveOrderProductModel
    {
        public string ProductId { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int ActiveOrderCount { get; set; }
    }
}
