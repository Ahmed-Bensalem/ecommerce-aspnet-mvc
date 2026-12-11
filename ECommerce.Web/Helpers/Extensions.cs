using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using System.Security.Claims;

namespace ECommerce.Web.Helpers;

public static class Extensions
{
    private static readonly CultureInfo Fr = CultureInfo.GetCultureInfo("fr-FR");

    // 1299.5 -> "1 299,500 DT"
    public static string ToDt(this decimal amount) => amount.ToString("N3", Fr) + " DT";

    public static string ToFrDate(this DateTime utc) => utc.ToLocalTime().ToString("dd/MM/yyyy HH:mm", Fr);

    public static string DisplayName(this Enum value) =>
        value.GetType().GetMember(value.ToString()).First()
            .GetCustomAttribute<DisplayAttribute>()?.GetName() ?? value.ToString();

    public static string GetId(this ClaimsPrincipal user) =>
        user.FindFirstValue(ClaimTypes.NameIdentifier)!;
}
