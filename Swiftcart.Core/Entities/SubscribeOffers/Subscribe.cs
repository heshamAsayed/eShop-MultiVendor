using SwiftCart.Core.Entities.Common;
using SwiftCart.Core.Entities.Categories;
using SwiftCart.Core.Entities.Identity;

namespace SwiftCart.Core.Entities.SubscribeOffers
{
    public class Subscribe : IdsEntity
    {
        public string Email { get; set; } = string.Empty;
        public DateTime SubscribedAt { get; set; } = DateTime.UtcNow;
        public bool IsSubscribe { get; set; } = true;
        public Category Category { get; set; }
        public ApplicationUser User { get; set; }

        public Subscribe() { }

        public Subscribe(string email, ApplicationUser user, Category category = null) : base()
        {
            if (string.IsNullOrWhiteSpace(email)) 
                throw new ArgumentException("Email is required.");

            Email = email;
            Category = category;
            User = user;
            SubscribedAt = DateTime.UtcNow;
        }

        public void Unsubscribe() => IsSubscribe = false;
    }
}