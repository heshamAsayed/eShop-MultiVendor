using SwiftCart.Core.Entities.Common;
using SwiftCart.Core.Entities.Common;

namespace SwiftCart.Core.Entities.Products
{
    public class Specifications : IdsEntity
    {
        public string ProductItemId { get; set; } = string.Empty;
        public virtual ProductItem ProductItem { get; set; } = null!;

        public string SpecKey { get; set; } = string.Empty;
        public string SpecValue { get; set; } = string.Empty;

        public Specifications() { }

        public Specifications(ProductItem productItem, string specKey, string specValue) : base()
        {
            ProductItem = productItem;
            ProductItemId = productItem.Id;
            SpecKey = specKey;
            SpecValue = specValue;
        }
    }
}
