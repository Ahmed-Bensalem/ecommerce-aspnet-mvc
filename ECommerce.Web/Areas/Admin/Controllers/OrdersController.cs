using ECommerce.Web.Models;
using ECommerce.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Areas.Admin.Controllers;

public class OrdersController(
    IOrderService orders,
    IInvoiceService invoices,
    IInvoiceMailQueue invoiceMail) : AdminController
{
    public async Task<IActionResult> Index(OrderStatus? status, int page = 1)
    {
        ViewBag.Status = status;
        return View(await orders.GetAllAsync(status, page));
    }

    public async Task<IActionResult> Details(int id)
    {
        var order = await orders.GetByIdAsync(id);
        return order == null ? NotFound() : View(order);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, OrderStatus status)
    {
        await orders.UpdateStatusAsync(id, status);
        TempData["Success"] = "Statut mis à jour.";
        return RedirectToAction(nameof(Details), new { id });
    }

    public async Task<IActionResult> Invoice(int id)
    {
        var order = await orders.GetByIdAsync(id);
        if (order == null) return NotFound();
        return File(invoices.Generate(order), "application/pdf", invoices.FileName(order));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult SendInvoice(int id)
    {
        invoiceMail.Enqueue(id);
        TempData["Success"] = "Facture en cours d'envoi.";
        return RedirectToAction(nameof(Details), new { id });
    }
}
