using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Models.Reviews
{
    public class UpdateReviewModel
    {
        [Required]
        public string Id { get; set; } = string.Empty;

        [Range(1, 5)]
        public int? Rating { get; set; }

        [StringLength(500)]
        public string? Comment { get; set; }
    }
}
