namespace SwiftCart.Models.Reviews
{
    /// <summary>
    /// Model for Review - mirrors Review entity structure
    /// </summary>
    public class GetReviewModel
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
        /// Nested replies
        /// </summary>
        public List<GetReviewReplyModel> Replies { get; set; } = new();
    }

    /// <summary>
    /// Model for ReviewReply - nested inside GetReviewModel.Replies
    /// </summary>
    public class GetReviewReplyModel
    {
        public string Id { get; set; } = string.Empty;

        public string UserId { get; set; } = string.Empty;

        public string UserFullName { get; set; } = string.Empty;

        public string Comment { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Last edit time
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Secondary nested replies
        /// </summary>
        public List<GetReviewReplyModel> Replies { get; set; } = new();
    }
}
