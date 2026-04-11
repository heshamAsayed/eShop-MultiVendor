using System.Text;
using SwiftCart.Application.DTOs.Product;

namespace SwiftCart.Helpers
{
    public static class ProductSearchQueryExtensions
    {
        public static string ToSearchQueryString(this ProductSearchQuery q, int? pageOverride = null)
        {
            var sb = new StringBuilder();
            void Append(string key, string? value)
            {
                if (string.IsNullOrEmpty(value)) return;
                if (sb.Length > 0) sb.Append('&');
                sb.Append(Uri.EscapeDataString(key));
                sb.Append('=');
                sb.Append(Uri.EscapeDataString(value));
            }

            Append("Keyword", q.Keyword);
            Append("CategoryId", q.CategoryId);
            Append("Brand", q.Brand);
            foreach (var b in q.Brands)
                Append("Brands", b);
            if (q.MinPrice.HasValue)
                Append("MinPrice", q.MinPrice.Value.ToString(System.Globalization.CultureInfo.InvariantCulture));
            if (q.MaxPrice.HasValue)
                Append("MaxPrice", q.MaxPrice.Value.ToString(System.Globalization.CultureInfo.InvariantCulture));
            if (q.MinRating.HasValue)
                Append("MinRating", q.MinRating.Value.ToString(System.Globalization.CultureInfo.InvariantCulture));
            Append("SortBy", q.SortBy);
            Append("PageSize", q.PageSize.ToString(System.Globalization.CultureInfo.InvariantCulture));
            var page = pageOverride ?? q.Page;
            Append("Page", page.ToString(System.Globalization.CultureInfo.InvariantCulture));

            return sb.Length == 0 ? string.Empty : "?" + sb;
        }
    }
}
