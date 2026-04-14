using eShop.Core.Entities.Common;
using eShop.Core.Entities.Categories;
using eShop.Core.Entities.Identity;

namespace eShop.Core.Entities.SubscribeOffers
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