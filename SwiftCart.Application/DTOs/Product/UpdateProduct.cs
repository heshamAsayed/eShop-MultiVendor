namespace SwiftCart.Application.DTOs.Product
{
    public class UpdateProduct
    {
        public Guid Id { get; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ThumbnailUrl { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string? Brand { get; set; }
        public string CategoryName { get; set; }
        public List<string>? Images { get; set; }
        public string? VideoUrl { get; set; }
        public string Color { get; set; }
        public string Size { get; set; }
        public bool HaveSpecificationsElectr { get; set; } = false;
    }
}