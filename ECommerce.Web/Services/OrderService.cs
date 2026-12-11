using System.Security.Cryptography;
using ECommerce.Web.Data;
using ECommerce.Web.Models;
using ECommerce.Web.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Web.Services;

public interface IOrderService
{
    decimal GetShippingCost(decimal subtotal);
    Task<(Order? Order, string? Error)> PlaceOrderAsync(string userId, CheckoutViewModel form);
    Task<List<Order>> GetUserOrdersAsync(string userId);
    Task<Order?> GetUserOrderAsync(string userId, string orderNumber);
    Task<PaginatedList<Order>> GetAllAsync(OrderStatus? status, int page, int pageSize = 15);
    Task<Order?> GetByIdAsync(int id);
    Task UpdateStatusAsync(int id, OrderStatus status);
}

public class OrderService(AppDbContext db) : IOrderService
{
    public const decimal FreeShippingFrom = 200m;
    public const decimal ShippingFee = 7m;

    public decimal GetShippingCost(decimal subtotal) =>
        subtotal == 0 || subtotal >= FreeShippingFrom ? 0 : ShippingFee;

    public async Task<(Order? Order, string? Error)> PlaceOrderAsync(string userId, CheckoutViewModel form)
    {
        await using var tx = await db.Database.BeginTransactionAsync();

        var cart = await db.Carts
            .Include(c => c.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart == null || cart.Items.Count == 0)
            return (null, "Votre panier est vide.");

        // Re-check stock here: it may have changed since the item was added.
        foreach (var item in cart.Items)
        {
            var p = item.Product!;
            if (!p.IsActive)
                return (null, $"« {p.Name} » n'est plus disponible.");
            if (item.Quantity > p.Stock)
                return (null, $"Stock insuffisant pour « {p.Name} » ({p.Stock} restant).");
        }

        var order = new Order
        {
            OrderNumber = await NewOrderNumberAsync(),
            UserId = userId,
            PaymentMethod = form.PaymentMethod,
            // Card payment is simulated, so we just treat it as paid.
            Status = form.PaymentMethod == PaymentMethod.Card ? OrderStatus.Paid : OrderStatus.Pending,
            ShippingFullName = form.FullName,
            ShippingPhone = form.Phone,
            ShippingAddress = form.Address,
            ShippingCity = form.City,
            ShippingPostalCode = form.PostalCode
        };

        foreach (var item in cart.Items)
        {
            var p = item.Product!;
            p.Stock -= item.Quantity;
            p.SoldCount += item.Quantity;

            order.Items.Add(new OrderItem
            {
                ProductId = p.Id,
                ProductName = p.Name,
                UnitPrice = p.Price,
                Quantity = item.Quantity
            });
        }

        order.Subtotal = order.Items.Sum(i => i.LineTotal);
        order.ShippingCost = GetShippingCost(order.Subtotal);
        order.Total = order.Subtotal + order.ShippingCost;

        db.Orders.Add(order);
        db.CartItems.RemoveRange(cart.Items);
        await db.SaveChangesAsync();
        await tx.CommitAsync();

        return (order, null);
    }

    // e.g. CMD-20261128-4F7A2C
    private async Task<string> NewOrderNumberAsync()
    {
        string number;
        do
        {
            number = $"CMD-{DateTime.UtcNow:yyyyMMdd}-{RandomNumberGenerator.GetHexString(6)}";
        } while (await db.Orders.AnyAsync(o => o.OrderNumber == number));
        return number;
    }

    public Task<List<Order>> GetUserOrdersAsync(string userId) =>
        db.Orders.AsNoTracking()
            .Include(o => o.Items)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

    public Task<Order?> GetUserOrderAsync(string userId, string orderNumber) =>
        db.Orders.AsNoTracking()
            .Include(o => o.User)
            .Include(o => o.Items).ThenInclude(i => i.Product).ThenInclude(p => p!.Images)
            .FirstOrDefaultAsync(o => o.UserId == userId && o.OrderNumber == orderNumber);

    public Task<PaginatedList<Order>> GetAllAsync(OrderStatus? status, int page, int pageSize = 15)
    {
        var query = db.Orders.AsNoTracking().Include(o => o.User).AsQueryable();
        if (status is OrderStatus s)
            query = query.Where(o => o.Status == s);

        return PaginatedList<Order>.CreateAsync(query.OrderByDescending(o => o.OrderDate), page, pageSize);
    }

    public Task<Order?> GetByIdAsync(int id) =>
        db.Orders.AsNoTracking()
            .Include(o => o.User)
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id);

    public async Task UpdateStatusAsync(int id, OrderStatus status)
    {
        var order = await db.Orders.FindAsync(id);
        if (order == null) return;

        order.Status = status;
        await db.SaveChangesAsync();
    }
}
