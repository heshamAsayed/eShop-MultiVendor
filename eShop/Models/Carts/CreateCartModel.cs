using System.ComponentModel.DataAnnotations;

namespace eShop.Models.Carts
{
    public class CreateCartModel
    {
        [Required]
        public string UserId { get; set; } = string.Empty;
    }
}
