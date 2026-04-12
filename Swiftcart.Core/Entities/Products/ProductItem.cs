using SwiftCart.Core.Entities.Common;
using SwiftCart.Core.Entities.Common;

namespace SwiftCart.Core.Entities.Products
{
    public class ProductItem : IdsEntity
    {
        public Product Product { get; set; }
        public string Color { get; set; } = string.Empty;
        public string Size { get; set; } = string.Empty;
        public ICollection<Resources> Images { get; set; } = new List<Resources>();
        public Specifications? Specifications { get; set; }

        public ProductItem() { }

        public ProductItem(Product product, string color, string size) : base()
        {
            Product = product;
            Color = color;
            Size = size;
            Images = new List<Resources>();
        }

        public void AddImages(IEnumerable<string> imageUrls)
        {
            foreach (var url in imageUrls)
            {
                if (!string.IsNullOrWhiteSpace(url) &&
                    !Images.Any(i => i.ResourceURL == url))
                {
                    Images.Add(new Resources(url, true));
                }
            }
        }

        public void AddVideoUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) 
                throw new ArgumentException("Video URL cannot be empty.");
            Images.Add(new Resources(url, false));
        }
    }
}
