using ECommerce.Web.Helpers;
using ECommerce.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Controllers;

[Authorize]
public class CartController(ICartService cart, IOrderService orders) : Controller
{
    public async Task<IActionResult> Index()
    {
        var c = await cart.GetCartAsync(User.GetId());
        ViewBag.Shipping = orders.GetShippingCost(c.Total);
        return View(c);
    }

    // Anonymous on purpose: a guest gets sent to login and lands back on the product page.
    [AllowAnonymous]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId, int quantity = 1, string? returnUrl = null)
    {
        var back = Url.IsLocalUrl(returnUrl) ? returnUrl : Url.Action("Details", "Products", new { id = productId })!;

        if (User.Identity?.IsAuthenticated != true)
        {
            TempData["Info"] = "Connectez-vous pour ajouter au panier.";
            return RedirectToAction("Login", "Account", new { returnUrl = back });
        }

        var error = await cart.AddAsync(User.GetId(), productId, quantity);
        if (error != null) TempData["Error"] = error;
        else TempData["Success"] = "Ajouté au panier.";

        return LocalRedirect(back);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int itemId, int quantity)
    {
        var error = await cart.UpdateAsync(User.GetId(), itemId, quantity);
        if (error != null) TempData["Error"] = error;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int itemId)
    {
        await cart.RemoveAsync(User.GetId(), itemId);
        return RedirectToAction(nameof(Index));
    }
}
