namespace SwiftCart.Models.Product
{
    public class GetProducts
    {
        public String Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ThumbnailUrl { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string? Brand { get; set; }
        public Guid CategoryId { get; set; }
        public int Sold { get; set; }
        public int Retrived { get; set; }
        public int Rate { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
