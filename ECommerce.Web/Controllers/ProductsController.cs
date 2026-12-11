using ECommerce.Web.Services;
using ECommerce.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Controllers;

public class ProductsController(IProductService products) : Controller
{
    public async Task<IActionResult> Index(ProductFilter filter)
    {
        var vm = new CatalogViewModel
        {
            Filter = filter,
            Products = await products.GetCatalogAsync(filter),
            Categories = await products.GetCategoriesAsync()
        };
        return View(vm);
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await products.GetDetailsAsync(id);
        if (product == null) return NotFound();

        return View(new ProductDetailsViewModel
        {
            Product = product,
            Related = await products.GetRelatedAsync(product)
        });
    }
}
