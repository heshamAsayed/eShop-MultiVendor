namespace SwiftCart.Models.Product
{
    public class EditProduct
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ThumbnailUrl { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string? Brand { get; set; }
        public string CategoryId { get; set; }
        public int Rate { get; set; }
        public DateTime? UpdatedAt { get; set; } = DateTime.Now;
    }
}
