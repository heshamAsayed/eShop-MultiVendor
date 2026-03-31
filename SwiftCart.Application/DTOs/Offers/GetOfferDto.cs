using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Application.DTOs.Offers
{
    public class GetOfferDto
    {
        public string Id { get; set; } = string.Empty;
        public string ProductId { get; set; } = string.Empty;
        public string? Title { get; set; }
        public string? Description { get; set; }
        public decimal DiscountPercentage { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ValidUntil { get; set; }
        public int? MaxUses { get; set; }
        public bool IsActive { get; set; }
    }
}
