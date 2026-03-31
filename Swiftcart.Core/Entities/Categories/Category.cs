using SwiftCart.Core.Entities.BaseEntities;

namespace SwiftCart.Core.Entities.Categories;

public class Category : IdsEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string? ImageUrl { get; private set; }


    protected Category() { }

    public Category(string name, string description, string? imageUrl = null) : base()
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Category name is required.");

        Name = name;
        Description = description;
        ImageUrl = imageUrl;
    }

}