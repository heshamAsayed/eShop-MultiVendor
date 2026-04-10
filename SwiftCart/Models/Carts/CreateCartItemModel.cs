using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Models.Carts
{
    public class CreateCartItemModel
    {
        public string ProductId { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}
