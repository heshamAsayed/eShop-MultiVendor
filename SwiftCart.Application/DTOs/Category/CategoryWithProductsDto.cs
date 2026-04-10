using SwiftCart.Application.DTOs.Product;

namespace SwiftCart.Application.DTOs.Category
{
    /// <summary>New DTO — returns a category together with its product list.</summary>
    public class CategoryWithProductsDto
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public List<GetProduct> Products { get; set; } = new();
    }
}
