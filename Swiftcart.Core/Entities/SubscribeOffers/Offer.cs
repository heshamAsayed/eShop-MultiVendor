using SwiftCart.Core.Entities.BaseEntities;
using SwiftCart.Core.Entities.Products;
namespace SwiftCart.Core.Entities.SubscribeOffers
{
    public class Offer : IdsEntity
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public Product Product { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ValidUntil { get; set; }
        public int? NumberOfUses { get; set; } = null; // null means unlimited uses
        public decimal DiscountPercentage { get; set; }
    }
}