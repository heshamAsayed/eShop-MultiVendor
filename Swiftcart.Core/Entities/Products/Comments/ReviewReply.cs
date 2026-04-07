using SwiftCart.Core.Entities.Common;
using SwiftCart.Core.Entities.Identity;

namespace SwiftCart.Core.Entities.Products.Comments
{
    public class ReviewReply : IdsEntity
    {
        public Review Review { get; set; }
        public ApplicationUser User { get; set; }
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public ICollection<ReviewReply> Replies { get; set; } = new List<ReviewReply>();

        protected ReviewReply() { }

        public ReviewReply(Review review, ApplicationUser user, string comment)
        {
            Review = review;
            User = user;
            Comment = comment;
            CreatedAt = DateTime.UtcNow;
        }

        public void EditReply(string comment)
        {
            Comment = comment;
            UpdatedAt = DateTime.UtcNow;
        }

        public void AddSecondaryReply(ReviewReply reply)
        {
            Replies.Add(reply);
        }
    }
}
