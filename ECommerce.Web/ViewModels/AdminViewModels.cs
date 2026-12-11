using System.ComponentModel.DataAnnotations;
using ECommerce.Web.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ECommerce.Web.ViewModels;

public class ProductFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Champ obligatoire")]
    [StringLength(150)]
    [Display(Name = "Nom")]
    public string Name { get; set; } = "";

    [StringLength(2000)]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Champ obligatoire")]
    [Range(0.001, 1_000_000, ErrorMessage = "Prix invalide")]
    [Display(Name = "Prix (DT)")]
    public decimal Price { get; set; }

    [Range(0, 100_000, ErrorMessage = "Stock invalide")]
    public int Stock { get; set; }

    [Display(Name = "Visible dans la boutique")]
    public bool IsActive { get; set; } = true;

    [Required(ErrorMessage = "Choisissez une catégorie")]
    [Display(Name = "Catégorie")]
    public int? CategoryId { get; set; }

    [Display(Name = "Ajouter des images")]
    public List<IFormFile>? NewImages { get; set; }

    [ValidateNever]
    public List<ProductImage> Images { get; set; } = new();

    [ValidateNever]
    public IEnumerable<SelectListItem> Categories { get; set; } = [];
}

public class DashboardViewModel
{
    public int ProductCount { get; set; }
    public int CategoryCount { get; set; }
    public int OrderCount { get; set; }
    public int CustomerCount { get; set; }
    public decimal Revenue { get; set; }
    public List<Order> LatestOrders { get; set; } = new();
    public List<Product> LowStock { get; set; } = new();
}
