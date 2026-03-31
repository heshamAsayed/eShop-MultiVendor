namespace SwiftCart.Application.DTOs.Product.ValueObjectDTOs
{
    public class ProductItemDTO
{
    public string Color { get; set; } = string.Empty;
    public string Size { get; set; } = string.Empty;
    public int Quantity { get; set; } 
    public decimal? PriceOverride { get; set; } 
}
}