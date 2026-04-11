using SwiftCart.Core.Entities.Categories;
using SwiftCart.Core.Entities.Common;
using SwiftCart.Core.Entities.Identity;
using SwiftCart.Core.Entities.Orders;
using SwiftCart.Core.Entities.Products.Comments;

namespace SwiftCart.Core.Entities.Products
{
    public class Product : BaseEntity
    {
        public string Description { get; set; } = string.Empty;
        public Resources Thumbnail { get; set; }
        public string? Brand { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int Sold { get; set; }
        public int Retireved { get; set; } = 0;
        public bool IsDeleted { get; set; }

        // Navigation Properties 
        public virtual VendorProfile Vendor { get; set; }
        public virtual Category Category { get; set; }
        public virtual ICollection<OrderItem> Items { get; set; }

        public virtual ICollection<ProductItem> ProductItems { get; set; }

        public virtual ICollection<Review> Reviews { get; set; }

        protected Product() : base() { }

        public Product(string name, string description, decimal price, int stock, VendorProfile seller, Category category) : base(name)
        {
            if (price <= 0) throw new ArgumentException("Price must be positive");
            Description = description;
            Price = price;
            Stock = stock;
            Vendor = seller;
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
            Retireved += quantity;
        }
    }
}