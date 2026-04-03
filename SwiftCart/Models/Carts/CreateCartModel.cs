using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Models.Carts
{
    public class CreateCartModel
    {
        [Required]
        public string UserId { get; set; } = string.Empty;
    }
}
