using ECommerce.Web.Models;

namespace ECommerce.Web.ViewModels;

public enum ProductSort
{
    Popular,
    Newest,
    PriceAsc,
    PriceDesc
}

public class ProductFilter
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public ProductSort Sort { get; set; } = ProductSort.Popular;
    public int Page { get; set; } = 1;

    // Keeps the current filters when building pagination links.
    public Dictionary<string, string?> ToRouteValues(int page) => new()
    {
        ["search"] = Search,
        ["categoryId"] = CategoryId?.ToString(),
        ["minPrice"] = MinPrice?.ToString(System.Globalization.CultureInfo.InvariantCulture),
        ["maxPrice"] = MaxPrice?.ToString(System.Globalization.CultureInfo.InvariantCulture),
        ["sort"] = Sort.ToString(),
        ["page"] = page.ToString()
    };
}

public class CatalogViewModel
{
    public ProductFilter Filter { get; set; } = new();
    public PaginatedList<Product> Products { get; set; } = null!;
    public List<Category> Categories { get; set; } = new();
}

public class HomeViewModel
{
    public List<Product> Popular { get; set; } = new();
    public List<Product> Newest { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
}

public class ProductDetailsViewModel
{
    public Product Product { get; set; } = null!;
    public List<Product> Related { get; set; } = new();
}
