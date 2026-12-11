using System.Diagnostics;
using ECommerce.Web.Models;
using ECommerce.Web.Services;
using ECommerce.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Controllers;

public class HomeController(IProductService products) : Controller
{
    public async Task<IActionResult> Index()
    {
        var vm = new HomeViewModel
        {
            Popular = await products.GetPopularAsync(4),
            Newest = await products.GetNewestAsync(4),
            Categories = await products.GetCategoriesAsync()
        };
        return View(vm);
    }

    [Route("Home/Status/{code:int}")]
    public IActionResult Status(int code) => View(code);

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
