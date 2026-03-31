using SwiftCart.Application.DTOs.Product.ValueObjectDTOs;

namespace SwiftCart.Application.DTOs.Product
{
    public class UpdateProduct
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ThumbnailUrl { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string? Brand { get; set; }
        public string CategoryId { get; set; } = string.Empty;
        public List<string>? Images { get; set; }
        public string? VideoUrl { get; set; }
        public List<ProductItemDTO> ProductItems { get; set; } = new();

        public bool IsElectronic => Specifications != null;
        public SpecificationsDto? Specifications { get; set; }
    }
}