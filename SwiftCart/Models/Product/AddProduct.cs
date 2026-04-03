using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Models.Product
{
    public class AddProduct
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string ThumbnailUrl { get; set; } = string.Empty;

        [Required, Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        [Required, Range(0, int.MaxValue)]
        public int Stock { get; set; }

        public string? Brand { get; set; }

        [Required]
        public string CategoryId { get; set; } = string.Empty;

        public List<string>? Images { get; set; }

        public string? VideoUrl { get; set; }

        [Required]
        public string Color { get; set; } = string.Empty;

        [Required]
        public string Size { get; set; } = string.Empty;
    }
}
