using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Models.Offers
{
    public class UpdateOfferModel
    {
        [Required]
        public string Id { get; set; } = string.Empty;

        public string? Title { get; set; }

        public string? Description { get; set; }

        [Range(1, 100)]
        public decimal? DiscountPercentage { get; set; }

        public DateTime? ValidUntil { get; set; }

        public int? MaxUses { get; set; }
    }
}
