namespace SwiftCart.Models.Orders;

public class CreateOrderModel
{
    public List<CreateOrderItemModel> Items { get; set; } = new();
    public string ShippingAddress { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
}
