using ECommerce.Web.Data;
using ECommerce.Web.Models;
using ECommerce.Web.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Areas.Admin.Controllers;

public class DashboardController(AppDbContext db) : AdminController
{
    public async Task<IActionResult> Index()
    {
        var vm = new DashboardViewModel
        {
            ProductCount = await db.Products.CountAsync(),
            CategoryCount = await db.Categories.CountAsync(),
            OrderCount = await db.Orders.CountAsync(),
            CustomerCount = await db.Users.CountAsync(),
            Revenue = await db.Orders.Where(o => o.Status != OrderStatus.Cancelled).SumAsync(o => (decimal?)o.Total) ?? 0,
            LatestOrders = await db.Orders.Include(o => o.User).OrderByDescending(o => o.OrderDate).Take(5).ToListAsync(),
            LowStock = await db.Products.Where(p => p.IsActive && p.Stock <= 5).OrderBy(p => p.Stock).Take(5).ToListAsync()
        };
        return View(vm);
    }
}
