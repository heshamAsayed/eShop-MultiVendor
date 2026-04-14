using System.ComponentModel.DataAnnotations;

namespace eShop.Models.Carts
{
    public class GetCartModel
    {
        public string Id { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public List<GetCartItemModel> Items { get; set; } = new();
        public decimal TotalPrice { get; set; }
    }
}
