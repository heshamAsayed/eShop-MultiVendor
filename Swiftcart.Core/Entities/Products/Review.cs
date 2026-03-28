using SwiftCart.Core.Entities.BaseEntities;
namespace SwiftCart.Core.Entities.Products
{
    public class Review : IdsEntity
    {
        public Product Product { get; set; }
        // public string UserId { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public bool IsReplay { get; set; } = false;
        public Review? ParentReviewId { get; set; }
        public List<Review> Replies { get; set; } = new List<Review>();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
