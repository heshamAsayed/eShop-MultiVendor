using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Models.Reviews
{
    public class GetReviewModel
    {
        public string Id { get; set; } = string.Empty;

        public string ProductId { get; set; } = string.Empty;

        public string UserId { get; set; } = string.Empty;

        public string UserFullName { get; set; } = string.Empty;

        public int Rating { get; set; }

        public string Comment { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public bool IsReply { get; set; }

        public string? ParentReviewId { get; set; }

        public List<GetReviewModel> Replies { get; set; } = new();
    }
}
