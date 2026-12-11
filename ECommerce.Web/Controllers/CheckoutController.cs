using ECommerce.Web.Helpers;
using ECommerce.Web.Models;
using ECommerce.Web.Services;
using ECommerce.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Controllers;

[Authorize]
public class CheckoutController(
    ICartService cart,
    IOrderService orders,
    IInvoiceMailQueue invoiceMail,
    UserManager<ApplicationUser> users) : Controller
{
    public async Task<IActionResult> Index()
    {
        var c = await cart.GetCartAsync(User.GetId());
        if (c.Items.Count == 0) return RedirectToAction("Index", "Cart");

        var user = await users.GetUserAsync(User);
        var vm = new CheckoutViewModel
        {
            FullName = user!.FullName.Trim(),
            Phone = user.PhoneNumber ?? "",
            Address = user.Address ?? "",
            City = user.City ?? "",
            PostalCode = user.PostalCode ?? ""
        };
        return View(await Fill(vm));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(CheckoutViewModel vm)
    {
        if (!ModelState.IsValid) return View(await Fill(vm));

        var (order, error) = await orders.PlaceOrderAsync(User.GetId(), vm);
        if (order == null)
        {
            TempData["Error"] = error;
            return RedirectToAction("Index", "Cart");
        }

        invoiceMail.Enqueue(order.Id);
        return RedirectToAction(nameof(Confirmation), new { id = order.OrderNumber });
    }

    public async Task<IActionResult> Confirmation(string id)
    {
        var order = await orders.GetUserOrderAsync(User.GetId(), id);
        return order == null ? NotFound() : View(order);
    }

    private async Task<CheckoutViewModel> Fill(CheckoutViewModel vm)
    {
        vm.Cart = await cart.GetCartAsync(User.GetId());
        vm.ShippingCost = orders.GetShippingCost(vm.Cart.Total);
        return vm;
    }
}
