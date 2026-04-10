namespace SwiftCart.Application.DTOs.Product
{
    /// <summary>New DTO — flat representation of a ProductItem variant used inside ProductDetailsDto.</summary>
    public class ProductItemDto
    {
        public string Id { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string Size { get; set; } = string.Empty;
        // AutoMapper flattens ICollection<Resources>.Select(r => r.ResourceURL) — handled manually in service
        public List<string> ImageUrls { get; set; } = new();
        public GetSpecificationsDto? Specifications { get; set; }
    }
}
