using SwiftCart.Core.Entities.BaseEntities;
namespace SwiftCart.Core.Entities.Products
{
    public class ProductItem : IdsEntity
    {
        public virtual Product Product { get; private set; } = null!;
        public string Color { get; private set; } = string.Empty;
        public string Size { get; private set; } = string.Empty;
        public string? VideoUrl { get; private set; }

        private readonly List<string> _images = new();
        public virtual IReadOnlyCollection<string> Images => _images.AsReadOnly();

        public virtual Specifications? Specifications { get; private set; }

        protected ProductItem() { }

        public ProductItem(Product product, string color, string size) : base()
        {
            Product = product;
            Color = color;
            Size = size;
        }

        // Adding images one by one or as a list
        public void AddImages(IEnumerable<string> imageUrls)
        {
            foreach (var url in imageUrls)
            {
                if (!string.IsNullOrWhiteSpace(url) && !_images.Contains(url))
                {
                    _images.Add(url);
                }
            }
        }

        // Add video URL
        public void SetVideoUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) throw new ArgumentException("Video URL cannot be empty.");
            VideoUrl = url;
        }

        public void AddSpecifications(Specifications specs) => Specifications = specs;
    }
}