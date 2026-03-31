using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Application.DTOs.Offers
{
    public class CreateOfferDto
    {
        [Required]
        public string ProductId { get; set; } = string.Empty;

        public string? Title { get; set; }

        public string? Description { get; set; }

        [Required, Range(1, 100)]
        public decimal DiscountPercentage { get; set; }

        public DateTime? ValidUntil { get; set; }

        public int? MaxUses { get; set; }
    }
}
