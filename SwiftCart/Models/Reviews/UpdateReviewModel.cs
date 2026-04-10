using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Models.Reviews
{
    /// <summary>
    /// Model for updating a Review
    /// </summary>
    public class UpdateReviewModel
    {
        [Required]
        public string Id { get; set; } = string.Empty;

        [Range(1, 5)]
        public int? Rating { get; set; }

        [StringLength(500)]
        public string? Comment { get; set; }
    }

    /// <summary>
    /// Model for updating a ReviewReply
    /// </summary>
    public class UpdateReviewReplyModel
    {
        [Required]
        public string Id { get; set; } = string.Empty;

        [Required, StringLength(500)]
        public string Comment { get; set; } = string.Empty;
    }
}
