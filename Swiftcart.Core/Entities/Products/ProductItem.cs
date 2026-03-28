using SwiftCart.Core.Entities.BaseEntities;
namespace SwiftCart.Core.Entities.Products
{
    public class ProductItem : IdsEntity
    {
        public Product product { get; set; }
        public List<string>? Images { get; set; }
        public string? VideoUrl { get; set; }

        // Product Information
        public Specifications? Specifications { get; set; }
        public string Color { get; set; }
        public string Size { get; set; }
        

    }
}