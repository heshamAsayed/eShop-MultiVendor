using System.ComponentModel.DataAnnotations;

namespace eShop.Models.Carts
{
    public class UpdateCartModel
    {
        [Required]
        public string CartId { get; set; } = string.Empty;

        [Required]
        public List<CreateCartItemModel> Items { get; set; } = new();
    }
}
