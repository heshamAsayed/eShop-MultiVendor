using eShop.Models.Category;
using eShop.Models.Product;

namespace eShop.Models
{
    public class ModelResponse
    {
        public IList<GetCategories>? Categories { get; set; }
        public IList<GetProducts>? Products { get; set; }
        public IList<int>? count { get; set; }
        //public GetUser? user { get; set; }
    }
}
