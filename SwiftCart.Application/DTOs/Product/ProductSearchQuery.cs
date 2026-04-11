namespace SwiftCart.Application.DTOs.Product
{
    /// <summary>Query string model for GET /Product (Index). Supports multiple brands via repeated <c>Brands</c> parameters.</summary>
    public class ProductSearchQuery
    {
        public string? Keyword { get; set; }
        public string? CategoryId { get; set; }
        /// <summary>Single brand filter (optional). Combined with <see cref="Brands"/> when both are set.</summary>
        public string? Brand { get; set; }
        public List<string> Brands { get; set; } = new();
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? MinRating { get; set; }
        public string SortBy { get; set; } = "default";
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 12;
    }
}
