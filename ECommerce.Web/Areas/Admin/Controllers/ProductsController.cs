using ECommerce.Web.Data;
using ECommerce.Web.Models;
using ECommerce.Web.Services;
using ECommerce.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Web.Areas.Admin.Controllers;

public class ProductsController(AppDbContext db, IImageStorage images) : AdminController
{
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        var query = db.Products.AsNoTracking().Include(p => p.Category).Include(p => p.Images).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.Contains(search));

        ViewBag.Search = search;
        return View(await PaginatedList<Product>.CreateAsync(query.OrderBy(p => p.Name), page, 15));
    }

    public async Task<IActionResult> Create() => View("Form", await WithCategories(new ProductFormViewModel()));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormViewModel vm)
    {
        if (!ModelState.IsValid) return View("Form", await WithCategories(vm));

        var product = new Product();
        Apply(vm, product);
        db.Products.Add(product);
        await SaveUploads(vm, product);
        await db.SaveChangesAsync();

        TempData["Success"] = "Produit ajouté.";
        return RedirectToAction(nameof(Edit), new { id = product.Id });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var p = await db.Products.Include(x => x.Images).FirstOrDefaultAsync(x => x.Id == id);
        if (p == null) return NotFound();

        var vm = new ProductFormViewModel
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            Stock = p.Stock,
            IsActive = p.IsActive,
            CategoryId = p.CategoryId,
            Images = p.Images.OrderByDescending(i => i.IsMain).ToList()
        };
        return View("Form", await WithCategories(vm));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductFormViewModel vm)
    {
        var product = await db.Products.Include(x => x.Images).FirstOrDefaultAsync(x => x.Id == id);
        if (product == null) return NotFound();

        if (!ModelState.IsValid)
        {
            vm.Images = product.Images.ToList();
            return View("Form", await WithCategories(vm));
        }

        Apply(vm, product);
        await SaveUploads(vm, product);
        await db.SaveChangesAsync();

        TempData["Success"] = "Produit enregistré.";
        return RedirectToAction(nameof(Edit), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await db.Products.Include(p => p.Images).FirstOrDefaultAsync(p => p.Id == id);
        if (product == null) return NotFound();

        foreach (var img in product.Images) images.Delete(img.Url);
        db.Products.Remove(product);
        await db.SaveChangesAsync();

        TempData["Success"] = "Produit supprimé.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SetMainImage(int imageId)
    {
        var img = await db.ProductImages.FindAsync(imageId);
        if (img == null) return NotFound();

        await db.ProductImages.Where(i => i.ProductId == img.ProductId)
            .ExecuteUpdateAsync(s => s.SetProperty(i => i.IsMain, i => i.Id == imageId));

        return RedirectToAction(nameof(Edit), new { id = img.ProductId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteImage(int imageId)
    {
        var img = await db.ProductImages.FindAsync(imageId);
        if (img == null) return NotFound();

        images.Delete(img.Url);
        db.ProductImages.Remove(img);
        await db.SaveChangesAsync();

        // If we just removed the main image, promote another one.
        if (img.IsMain)
        {
            var next = await db.ProductImages.FirstOrDefaultAsync(i => i.ProductId == img.ProductId);
            if (next != null)
            {
                next.IsMain = true;
                await db.SaveChangesAsync();
            }
        }

        return RedirectToAction(nameof(Edit), new { id = img.ProductId });
    }

    private static void Apply(ProductFormViewModel vm, Product p)
    {
        p.Name = vm.Name;
        p.Description = vm.Description;
        p.Price = vm.Price;
        p.Stock = vm.Stock;
        p.IsActive = vm.IsActive;
        p.CategoryId = vm.CategoryId!.Value;
    }

    private async Task SaveUploads(ProductFormViewModel vm, Product product)
    {
        if (vm.NewImages == null) return;

        foreach (var file in vm.NewImages)
        {
            var url = await images.SaveAsync(file);
            if (url == null)
            {
                TempData["Error"] = $"« {file.FileName} » ignorée (jpg, png, webp ou gif, 3 Mo max).";
                continue;
            }
            product.Images.Add(new ProductImage { Url = url, IsMain = !product.Images.Any() });
        }
    }

    private async Task<ProductFormViewModel> WithCategories(ProductFormViewModel vm)
    {
        vm.Categories = await db.Categories.OrderBy(c => c.Name)
            .Select(c => new SelectListItem(c.Name, c.Id.ToString()))
            .ToListAsync();
        return vm;
    }
}
