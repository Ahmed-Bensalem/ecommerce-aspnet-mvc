namespace ECommerce.Web.Services;

// Shop identity shown on invoices. Values live in appsettings.json ("Shop").
public class ShopSettings
{
    public string Name { get; set; } = "MaBoutique";
    public string Address { get; set; } = "";
    public string City { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
}
