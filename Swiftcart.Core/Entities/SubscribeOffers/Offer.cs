using SwiftCart.Core.Entities.Common;
using SwiftCart.Core.Entities.Products;

namespace SwiftCart.Core.Entities.SubscribeOffers
{
    public class Offer : IdsEntity
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public decimal DiscountPercentage { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ValidUntil { get; set; }
        public int? MaxUses { get; set; }
        public Product Product { get; set; }

        public Offer() { }

        public Offer(Product product, decimal discountPercentage, DateTime? validUntil = null, int? maxUses = null) : base()
        {
            if (discountPercentage <= 0 || discountPercentage > 100)
                throw new ArgumentException("Discount must be between 1 and 100.");

            Product = product;
            DiscountPercentage = discountPercentage;
            ValidUntil = validUntil;
            MaxUses = maxUses;
            CreatedAt = DateTime.UtcNow;
        }
    }
}
