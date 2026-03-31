using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Application.DTOs.Carts
{
    public class UpdateCartItemDto
    {
        [Required]
        public string CartItemId { get; set; } = string.Empty;

        [Required, Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
