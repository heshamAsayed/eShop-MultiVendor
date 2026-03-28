using SwiftCart.Core.Entities.Categories;
namespace SwiftCart.Core.Entities.SubscribeOffers
{
    public class Subscribe
    {
        // public User userId { get; set; }
        public string Email { get; set; }
        public Category? Category { get; set; }
        // public DateTime SubscribedAt { get; set; } = DateTime.UtcNow;
    }
}