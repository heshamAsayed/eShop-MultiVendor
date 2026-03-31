using SwiftCart.Core.Entities.BaseEntities;
using SwiftCart.Core.Entities.Categories;
using SwiftCart.Core.Entities.Identity;

namespace SwiftCart.Core.Entities.Products
{
    public class Product : BaseEntity
    {
        //public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public string ThumbnailUrl { get; private set; } = string.Empty;
        public string? Brand { get; private set; }
        public decimal Price { get; private set; }
        public int Stock { get; private set; }
        public int Sold { get; private set; } = 0;
        public int Returned { get; private set; } = 0;

        // Navigation Properties 
        public virtual ApplicationUser Seller { get; private set; } = null!;
        public virtual Category Category { get; private set; } = null!;

        private readonly List<ProductItem> _productItems = new();
        public virtual IReadOnlyCollection<ProductItem> ProductItems => _productItems.AsReadOnly();

        private readonly List<Review> _reviews = new();
        public virtual IReadOnlyCollection<Review> Reviews => _reviews.AsReadOnly();

        protected Product() : base() { }

        public Product(string name, string description, decimal price, int stock, ApplicationUser seller, Category category) : base(name)
        {
            if (price <= 0) throw new ArgumentException("Price must be positive");
            Description = description;
            Price = price;
            Stock = stock;
            Seller = seller;
            Category = category;
        }

        // Update Price
        public void UpdatePrice(decimal newPrice)
        {
            if (newPrice <= 0) throw new ArgumentException("Price must be positive");
            Price = newPrice;
            UpdatedAt = DateTime.UtcNow;
        }


        // Manage Stock
        public void ReduceStock(int quantity)
        {
            if (quantity > Stock) throw new InvalidOperationException("Not enough stock available.");
            Stock -= quantity;
            Sold += quantity;
        }

        public void ProcessReturn(int quantity)
        {
            if (quantity > Sold) throw new InvalidOperationException("Cannot return more than sold.");
            Stock += quantity;
            Sold -= quantity;
            Returned += quantity;
        }
    }
}