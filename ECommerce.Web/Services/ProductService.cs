using ECommerce.Web.Data;
using ECommerce.Web.Models;
using ECommerce.Web.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Web.Services;

public interface IProductService
{
    Task<PaginatedList<Product>> GetCatalogAsync(ProductFilter filter, int pageSize = 9);
    Task<Product?> GetDetailsAsync(int id);
    Task<List<Product>> GetRelatedAsync(Product product, int count = 4);
    Task<List<Product>> GetPopularAsync(int count);
    Task<List<Product>> GetNewestAsync(int count);
    Task<List<Category>> GetCategoriesAsync();
}

public class ProductService(AppDbContext db) : IProductService
{
    private IQueryable<Product> Visible() =>
        db.Products.AsNoTracking().Where(p => p.IsActive).Include(p => p.Images);

    public Task<PaginatedList<Product>> GetCatalogAsync(ProductFilter f, int pageSize = 9)
    {
        var query = Visible().Include(p => p.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.Search))
        {
            var term = f.Search.Trim();
            query = query.Where(p => p.Name.Contains(term) || (p.Description != null && p.Description.Contains(term)));
        }
        if (f.CategoryId is int catId)
            query = query.Where(p => p.CategoryId == catId);
        if (f.MinPrice is decimal min)
            query = query.Where(p => p.Price >= min);
        if (f.MaxPrice is decimal max)
            query = query.Where(p => p.Price <= max);

        query = f.Sort switch
        {
            ProductSort.Newest => query.OrderByDescending(p => p.CreatedAt),
            ProductSort.PriceAsc => query.OrderBy(p => p.Price),
            ProductSort.PriceDesc => query.OrderByDescending(p => p.Price),
            _ => query.OrderByDescending(p => p.SoldCount).ThenBy(p => p.Name)
        };

        return PaginatedList<Product>.CreateAsync(query, f.Page, pageSize);
    }

    public Task<Product?> GetDetailsAsync(int id) =>
        Visible().Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);

    public Task<List<Product>> GetRelatedAsync(Product product, int count = 4) =>
        Visible()
            .Where(p => p.CategoryId == product.CategoryId && p.Id != product.Id)
            .OrderByDescending(p => p.SoldCount)
            .Take(count)
            .ToListAsync();

    public Task<List<Product>> GetPopularAsync(int count) =>
        Visible().OrderByDescending(p => p.SoldCount).Take(count).ToListAsync();

    public Task<List<Product>> GetNewestAsync(int count) =>
        Visible().OrderByDescending(p => p.CreatedAt).Take(count).ToListAsync();

    public Task<List<Category>> GetCategoriesAsync() =>
        db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
}
