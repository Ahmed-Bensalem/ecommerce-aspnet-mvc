using ECommerce.Web.Data;
using ECommerce.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Web.Areas.Admin.Controllers;

public class CategoriesController(AppDbContext db) : AdminController
{
    public async Task<IActionResult> Index()
    {
        var list = await db.Categories
            .OrderBy(c => c.Name)
            .Select(c => new { Category = c, Count = c.Products.Count })
            .ToListAsync();

        ViewBag.Counts = list.ToDictionary(x => x.Category.Id, x => x.Count);
        return View(list.Select(x => x.Category).ToList());
    }

    public IActionResult Create() => View("Form", new Category());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category category)
    {
        if (await NameTaken(category)) ModelState.AddModelError(nameof(Category.Name), "Ce nom existe déjà.");
        if (!ModelState.IsValid) return View("Form", category);

        db.Categories.Add(category);
        await db.SaveChangesAsync();
        TempData["Success"] = "Catégorie ajoutée.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var category = await db.Categories.FindAsync(id);
        return category == null ? NotFound() : View("Form", category);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Category category)
    {
        if (id != category.Id) return BadRequest();
        if (await NameTaken(category)) ModelState.AddModelError(nameof(Category.Name), "Ce nom existe déjà.");
        if (!ModelState.IsValid) return View("Form", category);

        db.Categories.Update(category);
        await db.SaveChangesAsync();
        TempData["Success"] = "Catégorie modifiée.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await db.Categories.Include(c => c.Products).FirstOrDefaultAsync(c => c.Id == id);
        if (category == null) return NotFound();

        if (category.Products.Count > 0)
        {
            TempData["Error"] = "Impossible : cette catégorie contient des produits.";
            return RedirectToAction(nameof(Index));
        }

        db.Categories.Remove(category);
        await db.SaveChangesAsync();
        TempData["Success"] = "Catégorie supprimée.";
        return RedirectToAction(nameof(Index));
    }

    private Task<bool> NameTaken(Category c) =>
        db.Categories.AnyAsync(x => x.Name == c.Name && x.Id != c.Id);
}
