using SwiftCart.Core.Entities.Common;
using SwiftCart.Core.Entities.Products;

namespace SwiftCart.Core.Entities.Categories;

public class Category : IdsEntity
{
    public string Name { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public string? ICon { get; set; }
    public Product Products { get; set; }


    protected Category() { }

    public Category(string name, string description, string? icon = null, string? imageUrl = null) : base()
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Category name is required.");

        Name = name;
        Description = description;
        ICon = icon;
        ImageUrl = imageUrl;
    }

}