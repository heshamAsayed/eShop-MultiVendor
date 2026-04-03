using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Models.Carts
{
    public class UpdateCartItemModel
    {
        [Required]
        public string CartItemId { get; set; } = string.Empty;

        [Required, Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
