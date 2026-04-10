using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Application.DTOs.Product
{
    /// <summary>
    /// DTO for creating a new Review
    /// </summary>
    public class CreateReviewDto
    {
        [Required]
        public string ProductId { get; set; } = string.Empty;

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required, Range(1, 5)]
        public int Rating { get; set; }

        [Required, StringLength(500)]
        public string Comment { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO for creating a reply to a review
    /// </summary>
    public class CreateReviewReplyDto
    {
        [Required]
        public string ReviewId { get; set; } = string.Empty;

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required, StringLength(500)]
        public string Comment { get; set; } = string.Empty;
    }
}
