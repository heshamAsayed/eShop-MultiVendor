using SwiftCart.Core.Entities.BaseEntities;
using SwiftCart.Core.Entities.Categories;
namespace SwiftCart.Core.Entities.Products
{
    public class Product : BaseEntity
    {
        public string Description { get; set; }
        public string ThumbnailUrl { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string? Brand { get; set; }
        public Category Category { get; set; }
        public ProductItem ProductItem { get; set; }

        public int Sold { get; set; } = 0;
        public int Retrived { get; set; } = 0;

    }
}