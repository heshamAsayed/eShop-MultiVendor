using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Models.Orders
{
    public class CreateOrderItemModel
    {
        [Required]
        public string ProductId { get; set; } = string.Empty;

        [Required, Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
