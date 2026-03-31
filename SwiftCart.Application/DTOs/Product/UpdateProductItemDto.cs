using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Application.DTOs.Product
{
    public class UpdateProductItemDto
    {
        [Required]
        public string Id { get; set; } = string.Empty;

        public string? Color { get; set; }

        public string? Size { get; set; }

        public List<string>? Images { get; set; }

        public string? VideoUrl { get; set; }

        public UpdateSpecificationsDto? Specifications { get; set; }
    }
}
