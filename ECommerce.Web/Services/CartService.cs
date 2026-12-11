using ECommerce.Web.Data;
using ECommerce.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Web.Services;

public interface ICartService
{
    Task<Cart> GetCartAsync(string userId);
    Task<int> CountAsync(string userId);
    Task<string?> AddAsync(string userId, int productId, int quantity);
    Task<string?> UpdateAsync(string userId, int itemId, int quantity);
    Task RemoveAsync(string userId, int itemId);
}

// Methods returning string? give back an error message, or null when it worked.
public class CartService(AppDbContext db) : ICartService
{
    public async Task<Cart> GetCartAsync(string userId)
    {
        var cart = await db.Carts
            .Include(c => c.Items).ThenInclude(i => i.Product).ThenInclude(p => p!.Images)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart == null)
        {
            cart = new Cart { UserId = userId };
            db.Carts.Add(cart);
            await db.SaveChangesAsync();
        }
        return cart;
    }

    public async Task<int> CountAsync(string userId) =>
        await db.CartItems.Where(i => i.Cart!.UserId == userId).SumAsync(i => (int?)i.Quantity) ?? 0;

    public async Task<string?> AddAsync(string userId, int productId, int quantity)
    {
        if (quantity < 1) return "Quantité invalide.";

        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == productId && p.IsActive);
        if (product == null) return "Produit introuvable.";

        var cart = await GetCartAsync(userId);
        var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
        var newQty = (item?.Quantity ?? 0) + quantity;

        if (newQty > product.Stock)
            return product.Stock == 0
                ? "Ce produit est en rupture de stock."
                : $"Il ne reste que {product.Stock} en stock.";

        if (item == null)
            cart.Items.Add(new CartItem { ProductId = productId, Quantity = quantity });
        else
            item.Quantity = newQty;

        cart.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return null;
    }

    public async Task<string?> UpdateAsync(string userId, int itemId, int quantity)
    {
        var item = await db.CartItems.Include(i => i.Product)
            .FirstOrDefaultAsync(i => i.Id == itemId && i.Cart!.UserId == userId);
        if (item == null) return "Article introuvable.";

        if (quantity < 1)
        {
            db.CartItems.Remove(item);
        }
        else
        {
            if (quantity > item.Product!.Stock)
                return $"Il ne reste que {item.Product.Stock} en stock.";
            item.Quantity = quantity;
        }

        await db.SaveChangesAsync();
        return null;
    }

    public async Task RemoveAsync(string userId, int itemId)
    {
        var item = await db.CartItems.FirstOrDefaultAsync(i => i.Id == itemId && i.Cart!.UserId == userId);
        if (item == null) return;

        db.CartItems.Remove(item);
        await db.SaveChangesAsync();
    }
}
