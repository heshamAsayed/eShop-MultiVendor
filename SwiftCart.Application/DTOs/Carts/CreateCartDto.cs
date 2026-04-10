using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Application.DTOs.Carts
{
    public class CreateCartDto
    {
        [Required]
        public string ProductId { get; set; } = null!;
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; } = 1;

    }
}
