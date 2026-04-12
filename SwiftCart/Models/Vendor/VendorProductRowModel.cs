namespace SwiftCart.Models.Vendor
{
    public class VendorProductRowModel
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public int Stock { get; set; }
        public decimal Price { get; set; }
        public int Sold { get; set; }
        public int ReturnsCount { get; set; }
        public string? ThumbnailUrl { get; set; }
    }
}
