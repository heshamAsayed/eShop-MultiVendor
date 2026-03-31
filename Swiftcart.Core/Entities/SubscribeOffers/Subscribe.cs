using SwiftCart.Core.Entities.BaseEntities;
using SwiftCart.Core.Entities.Categories;
using SwiftCart.Core.Entities.Identity;
namespace SwiftCart.Core.Entities.SubscribeOffers
{
    public class Subscribe : IdsEntity
    {
        public string Email { get; private set; } = string.Empty;
        public DateTime SubscribedAt { get; private set; } = DateTime.UtcNow;
        //public DateTime? UnsubscribeAt { get; private set; }
        public bool IsSubscribe { get; private set; } = true;


        // Navigation Properties
        public virtual Category? Category { get; private set; }
        public virtual ApplicationUser? User { get; private set; }

        protected Subscribe() { }

        public Subscribe(string email, ApplicationUser? user, Category? category = null) : base()
        {
            if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Email is required.");

            Email = email;
            Category = category;
            User = user;
        }

        public void Unsubscribe() => IsSubscribe = false;
    }
}