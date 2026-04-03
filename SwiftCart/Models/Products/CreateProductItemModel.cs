using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Models.Products
{
    public class CreateProductItemModel
    {
        [Required]
        public string ProductId { get; set; } = string.Empty;

        [Required]
        public string Color { get; set; } = string.Empty;

        [Required]
        public string Size { get; set; } = string.Empty;

        public List<string> Images { get; set; } = new();

        public string? VideoUrl { get; set; }

        public CreateSpecificationsModel? Specifications { get; set; }
    }
}
