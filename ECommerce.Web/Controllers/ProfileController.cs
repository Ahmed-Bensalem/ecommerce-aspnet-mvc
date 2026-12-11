using ECommerce.Web.Helpers;
using ECommerce.Web.Models;
using ECommerce.Web.Services;
using ECommerce.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Controllers;

[Authorize]
public class ProfileController(
    UserManager<ApplicationUser> users,
    SignInManager<ApplicationUser> signIn,
    IOrderService orders,
    IInvoiceService invoices,
    IInvoiceMailQueue invoiceMail) : Controller
{
    public async Task<IActionResult> Index()
    {
        var user = await users.GetUserAsync(User);
        var profile = new ProfileViewModel
        {
            FirstName = user!.FirstName,
            LastName = user.LastName,
            Email = user.Email!,
            PhoneNumber = user.PhoneNumber,
            Address = user.Address,
            City = user.City,
            PostalCode = user.PostalCode
        };
        return View(new ProfilePageViewModel
        {
            Profile = profile,
            Orders = await orders.GetUserOrdersAsync(user.Id)
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Index([Bind(Prefix = "Profile")] ProfileViewModel vm)
    {
        var user = await users.GetUserAsync(User);
        if (!ModelState.IsValid)
        {
            vm.Email = user!.Email!;
            return View(new ProfilePageViewModel { Profile = vm, Orders = await orders.GetUserOrdersAsync(user.Id) });
        }

        user!.FirstName = vm.FirstName;
        user.LastName = vm.LastName;
        user.PhoneNumber = vm.PhoneNumber;
        user.Address = vm.Address;
        user.City = vm.City;
        user.PostalCode = vm.PostalCode;
        await users.UpdateAsync(user);

        TempData["Success"] = "Profil mis à jour.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Password() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Password(ChangePasswordViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var user = await users.GetUserAsync(User);
        var result = await users.ChangePasswordAsync(user!, vm.CurrentPassword, vm.NewPassword);
        if (!result.Succeeded)
        {
            ModelState.AddModelError("", result.Errors.Any(e => e.Code == "PasswordMismatch")
                ? "Mot de passe actuel incorrect."
                : string.Join(" ", result.Errors.Select(e => e.Description)));
            return View(vm);
        }

        await signIn.RefreshSignInAsync(user!);
        TempData["Success"] = "Mot de passe modifié.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Order(string id)
    {
        var order = await orders.GetUserOrderAsync(User.GetId(), id);
        return order == null ? NotFound() : View(order);
    }

    public async Task<IActionResult> Invoice(string id)
    {
        var order = await orders.GetUserOrderAsync(User.GetId(), id);
        if (order == null) return NotFound();
        return File(invoices.Generate(order), "application/pdf", invoices.FileName(order));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ResendInvoice(string id)
    {
        var order = await orders.GetUserOrderAsync(User.GetId(), id);
        if (order == null) return NotFound();

        invoiceMail.Enqueue(order.Id);
        TempData["Success"] = $"Facture renvoyée à {order.User!.Email}.";
        return RedirectToAction(nameof(Order), new { id });
    }
}
