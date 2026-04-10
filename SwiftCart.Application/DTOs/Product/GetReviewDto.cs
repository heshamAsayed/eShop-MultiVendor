using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Application.DTOs.Product
{
    /// <summary>
    /// DTO for Review entity - includes nested replies
    /// </summary>
    public class GetReviewDto
    {
        public string Id { get; set; } = string.Empty;

        public string ProductId { get; set; } = string.Empty;

        public string UserId { get; set; } = string.Empty;

        public string UserFullName { get; set; } = string.Empty;

        /// <summary>
        /// Rating from 1-5
        /// </summary>
        public int Rating { get; set; }

        public string Comment { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Nested replies (ReviewReply entities)
        /// </summary>
        public List<GetReviewReplyDto> Replies { get; set; } = new();
    }

    /// <summary>
    /// DTO for ReviewReply entity - nested inside GetReviewDto.Replies
    /// </summary>
    public class GetReviewReplyDto
    {
        public string Id { get; set; } = string.Empty;

        public string UserId { get; set; } = string.Empty;

        public string UserFullName { get; set; } = string.Empty;

        public string Comment { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Last edit time for replies
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Secondary replies (nested replies inside replies)
        /// </summary>
        public List<GetReviewReplyDto> Replies { get; set; } = new();
    }
}
