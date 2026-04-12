namespace SwiftCart.Application.DTOs.Vendor
{
    public class VendorProductRowDto
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int Stock { get; set; }
        public decimal Price { get; set; }
        public int Sold { get; set; }
        /// <summary>Maps from entity <c>Product.Retireved</c>.</summary>
        public int ReturnsCount { get; set; }
        public string? ThumbnailUrl { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }
}
