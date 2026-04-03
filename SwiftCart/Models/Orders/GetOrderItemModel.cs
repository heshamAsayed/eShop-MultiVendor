using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Models.Orders
{
    public class GetOrderItemModel
    {
        public string Id { get; set; } = string.Empty;

        public string ProductId { get; set; } = string.Empty;

        public string ProductName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal PriceAtPurchase { get; set; }

        public decimal TotalPrice { get; set; }
    }
}
