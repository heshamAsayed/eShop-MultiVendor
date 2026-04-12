namespace SwiftCart.Application.DTOs.Product
{
    public class GetProduct
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ThumbnailUrl { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string? Brand { get; set; }
        public string CategoryId { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string SellerName { get; set; } = string.Empty;
        public bool IsInStock => Stock > 0;
        public double AverageRating { get; set; }
        public int Sold { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public List<GetProductItemDto> ProductItems { get; set; } = new();
        public List<GetReviewDto> Reviews { get; set; } = new();
    }
}