using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Application.DTOs.Product
{
    /// <summary>
    /// DTO for updating a Review
    /// </summary>
    public class UpdateReviewDto
    {
        [Required]
        public string Id { get; set; } = string.Empty;

        [Range(1, 5)]
        public int? Rating { get; set; }

        [StringLength(500)]
        public string? Comment { get; set; }
    }

    /// <summary>
    /// DTO for updating a ReviewReply
    /// </summary>
    public class UpdateReviewReplyDto
    {
        [Required]
        public string Id { get; set; } = string.Empty;

        [Required, StringLength(500)]
        public string Comment { get; set; } = string.Empty;
    }
}
