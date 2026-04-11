namespace SwiftCart.Application.DTOs.Product
{
    public class ProductSearchResultDto
    {
        public IEnumerable<GetProduct> Products { get; set; } = Array.Empty<GetProduct>();
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
        public IEnumerable<string> AvailableBrands { get; set; } = Array.Empty<string>();
        public IEnumerable<CategoryDto> AvailableCategories { get; set; } = Array.Empty<CategoryDto>();
        public decimal MaxAvailablePrice { get; set; }
        public ProductSearchQuery Query { get; set; } = new();
    }
}
