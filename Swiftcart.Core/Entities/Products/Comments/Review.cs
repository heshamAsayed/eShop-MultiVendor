using SwiftCart.Core.Entities.Common;
using SwiftCart.Core.Entities.Identity;

namespace SwiftCart.Core.Entities.Products.Comments
{
    public class Review : IdsEntity
    {
        public Product Product { get; set; }
        public ApplicationUser User { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<ReviewReply> Replies { get; set; } = new List<ReviewReply>();

        protected Review() { }

        public Review(Product product, ApplicationUser user, int rating, string comment) : base()
        {
            ValidateRating(rating);
            Product = product;
            User = user;
            Comment = comment;
            Rating = rating;
        }

        public void AddReply(ReviewReply reply)
        {
            Replies.Add(reply);
        }

        private void ValidateRating(int rate)
        {
            if (rate < 1 || rate > 5)
                throw new ArgumentOutOfRangeException(nameof(rate), "Rating must be between 1 and 5");
        }
    }
}
