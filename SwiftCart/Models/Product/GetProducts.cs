using SwiftCart.Models.Reviews;
using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Models.Product
{
    public class GetProducts
    {
        [Required]
        public string Id { get; set; } = string.Empty;

        [Required]
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string ThumbnailUrl { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int Stock { get; set; }

        public string? Brand { get; set; }

        public string CategoryId { get; set; } = string.Empty;

        public int Sold { get; set; }

        public int Rate { get; set; }

        public DateTime CreateAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
        public IList<GetReviewModel> reviews { get; set; } = new List<GetReviewModel>();
    }
}
