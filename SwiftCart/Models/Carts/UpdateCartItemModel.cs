namespace SwiftCart.Models.Carts;

public class UpdateCartItemModel
{
    public string CartItemId { get; set; } = string.Empty;
    public int Quantity { get; set; }
}
