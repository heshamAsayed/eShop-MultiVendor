using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Application.DTOs.Carts
{
    /// <summary>New DTO — input for adding a product to the cart. Contains UserId resolved from auth token.</summary>
    public class AddToCartDto
    {
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public string ProductId { get; set; } = string.Empty;

        [Required, Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; } = 1;
    }
}
