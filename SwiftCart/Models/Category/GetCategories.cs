using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Models.Category
{
    public class GetCategories
    {
        [Required]
        public String Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string Description { get; set; }
        public string? ImageUrl { get; set; }
        public int? ProductCount { get; set; } = 0;
    }
}
