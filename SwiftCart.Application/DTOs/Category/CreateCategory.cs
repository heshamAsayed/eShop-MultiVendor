using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Application.DTOs.Category
{
    public class CreateCategory
    {
        [Required(ErrorMessage = "Category Name is required")]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }

    }
}
