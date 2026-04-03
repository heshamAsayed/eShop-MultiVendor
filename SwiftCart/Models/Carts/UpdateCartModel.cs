using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Models.Carts
{
    public class UpdateCartModel
    {
        [Required]
        public string CartId { get; set; } = string.Empty;

        [Required]
        public List<CreateCartItemModel> Items { get; set; } = new();
    }
}
