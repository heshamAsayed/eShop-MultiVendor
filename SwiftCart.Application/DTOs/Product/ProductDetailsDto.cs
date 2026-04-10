namespace SwiftCart.Application.DTOs.Product
{
    /// <summary>
    /// New DTO — full product detail page data:
    /// basic info + reviews + seller + variants (ProductItems).
    /// </summary>
    public class ProductDetailsDto
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ThumbnailResourceURL { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int Sold { get; set; }
        public string? Brand { get; set; }
        public bool IsInStock => Stock > 0;

        // Category
        public string CategoryName { get; set; } = string.Empty;

        // Seller / Vendor
        public string VendorStoreName { get; set; } = string.Empty;
        public bool VendorIsApproved { get; set; }

        // Ratings
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }

        // Reviews
        public List<GetReviewDto> Reviews { get; set; } = new();

        // Variants
        public List<ProductItemDto> ProductItems { get; set; } = new();
    }
}
