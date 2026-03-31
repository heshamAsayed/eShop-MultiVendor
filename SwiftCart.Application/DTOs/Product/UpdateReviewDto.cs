using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Application.DTOs.Product
{
    public class UpdateReviewDto
    {
        [Required]
        public string Id { get; set; } = string.Empty;

        [Range(1, 5)]
        public int? Rating { get; set; }

        [StringLength(500)]
        public string? Comment { get; set; }
    }
}
