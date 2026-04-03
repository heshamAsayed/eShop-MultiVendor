using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Models.Products
{
    public class GetProductItemModel
    {
        public string Id { get; set; } = string.Empty;

        public string ProductId { get; set; } = string.Empty;

        public string Color { get; set; } = string.Empty;

        public string Size { get; set; } = string.Empty;

        public List<string> Images { get; set; } = new();

        public string? VideoUrl { get; set; }

        public GetSpecificationsModel? Specifications { get; set; }
    }
}
