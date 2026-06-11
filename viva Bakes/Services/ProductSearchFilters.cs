using viva_Bakes.Models;

namespace viva_Bakes.Services
{
    public static class ProductSearchFilters
    {
        public static List<Product> Apply(IEnumerable<Product> products, string? query)
        {
            var list = products.ToList();
            if (string.IsNullOrWhiteSpace(query))
            {
                return list;
            }

            var term = query.Trim();
            return list.Where(p =>
                p.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                p.Description.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                p.Id.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
        }
    }
}
