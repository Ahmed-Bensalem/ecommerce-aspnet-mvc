using ECommerce.Web.Helpers;
using ECommerce.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.ViewComponents;

public class CartBadgeViewComponent(ICartService cart) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var count = User.Identity?.IsAuthenticated == true
            ? await cart.CountAsync(UserClaimsPrincipal.GetId())
            : 0;
        return View(count);
    }
}
