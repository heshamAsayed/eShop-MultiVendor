using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Models.Reviews
{
    /// <summary>
    /// Model for creating a Review
    /// </summary>
    public class CreateReviewModel
    {
        [Required]
        public string ProductId { get; set; } = string.Empty;

        /// <summary>Set by the controller from the authenticated user; not posted from the form.</summary>
        public string UserId { get; set; } = string.Empty;

        [Required, Range(1, 5)]
        public int Rating { get; set; }

        [Required, StringLength(500)]
        public string Comment { get; set; } = string.Empty;
    }

    /// <summary>
    /// Model for creating a reply to a review
    /// </summary>
    public class CreateReviewReplyModel
    {
        [Required]
        public string ReviewId { get; set; } = string.Empty;

        /// <summary>Set by the controller from the authenticated user; not posted from the form.</summary>
        public string UserId { get; set; } = string.Empty;

        [Required, StringLength(500)]
        public string Comment { get; set; } = string.Empty;
    }
}
