using SwiftCart.Models.Category;
using SwiftCart.Models.Product;

namespace SwiftCart.Models
{
    public class ModelResponse
    {
        public IList<GetCategories>? Categories { get; set; }
        public IList<GetProducts>? Products { get; set; }
        public IList<int>? count { get; set; }
        //public GetUser? user { get; set; }
    }
}
