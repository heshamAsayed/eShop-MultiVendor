using SwiftCart.Core.Entities.Categories;
namespace SwiftCart.Application.DTOs.Product
{
    public class GetProduct
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string ThumbnailUrl { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string? Brand { get; set; }
        public string CategoryName { get; set; }
    }
}
