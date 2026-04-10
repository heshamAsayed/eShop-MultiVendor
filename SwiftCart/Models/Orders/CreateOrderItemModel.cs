namespace SwiftCart.Models.Orders;

public class CreateOrderItemModel
{
    public string ProductId { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}
