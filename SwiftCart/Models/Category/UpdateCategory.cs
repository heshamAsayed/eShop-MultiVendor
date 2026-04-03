using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Models.Category
{
    public class UpdateCategory
    {
        [Required]
        public string Id { get; set; } = string.Empty;

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }
    }
}
