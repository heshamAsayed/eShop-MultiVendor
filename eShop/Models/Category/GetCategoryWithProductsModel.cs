using eShop.Models.Product;

namespace eShop.Models.Category
{
public class GetCategoryWithProductsModel
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public IList<GetProducts> Products { get; set; } = new List<GetProducts>();
}
}
