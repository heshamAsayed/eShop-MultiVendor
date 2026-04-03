using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Models.Orders
{
    public class CreateOrderModel
    {
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public List<CreateOrderItemModel> Items { get; set; } = new();
    }
}
