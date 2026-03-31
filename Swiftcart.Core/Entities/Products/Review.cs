using SwiftCart.Core.Entities.BaseEntities;
using SwiftCart.Core.Entities.Identity;
namespace SwiftCart.Core.Entities.Products
{
    public class Review : IdsEntity
    {
        public virtual Product Product { get; private set; } = null!;
        public virtual ApplicationUser User { get; private set; } = null!;
        public int Rating { get; private set; } // 1 to 5
        public string Comment { get; private set; } = string.Empty;
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

        // Self-referencing for replies
        public bool IsReply { get; private set; } = false;
        public virtual Review? ParentReview { get; private set; }

        private readonly List<Review> _replies = new();
        public virtual IReadOnlyCollection<Review> Replies => _replies.AsReadOnly();

        protected Review() { }

        public Review(Product product, ApplicationUser user, int rating, string comment) : base()
        {
            if (rating < 1 || rating > 5) throw new ArgumentException("Rating must be between 1 and 5.");
            Product = product;
            User = user;
            Rating = rating;
            Comment = comment;
        }

        public void AddReply(Review reply)
        {
            reply.IsReply = true;
            reply.ParentReview = this;
            _replies.Add(reply);
        }
    }
}
