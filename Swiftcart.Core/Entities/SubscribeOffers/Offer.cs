using SwiftCart.Core.Entities.BaseEntities;
using SwiftCart.Core.Entities.Products;
namespace SwiftCart.Core.Entities.SubscribeOffers
{
    public class Offer : IdsEntity
    {
        public string? Title { get; private set; }
        public string? Description { get; private set; }
        public decimal DiscountPercentage { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public DateTime? ValidUntil { get; private set; }
        public int? MaxUses { get; private set; } // Null = Unlimited

        // Navigation Property
        public virtual Product Product { get; private set; } = null!;

        protected Offer() { }

        public Offer(Product product, decimal discountPercentage, DateTime? validUntil = null, int? maxUses = null) : base()
        {
            if (discountPercentage <= 0 || discountPercentage > 100)
                throw new ArgumentException("Discount must be between 1 and 100.");

            Product = product;
            DiscountPercentage = discountPercentage;
            ValidUntil = validUntil;
            MaxUses = maxUses;
        }

        // Logic: Check if the offer is still active
        public bool IsActive => (ValidUntil == null || ValidUntil > DateTime.UtcNow) &&
                                (MaxUses == null || MaxUses > 0);

        public void UpdateDetails(string title, string description, decimal? discountPercentage = null)
        {
            Title = title;
            Description = description;
            if (discountPercentage != null)
                DiscountPercentage = discountPercentage.Value;
        }
    }
}