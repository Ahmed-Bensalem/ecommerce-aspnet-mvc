using System.ComponentModel.DataAnnotations;

namespace ECommerce.Web.Models;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire")]
    [StringLength(150)]
    [Display(Name = "Nom")]
    public string Name { get; set; } = "";

    [StringLength(2000)]
    public string? Description { get; set; }

    [Range(0.01, 1_000_000, ErrorMessage = "Prix invalide")]
    [Display(Name = "Prix")]
    public decimal Price { get; set; }

    [Range(0, 100_000)]
    public int Stock { get; set; }

    [Display(Name = "Actif")]
    public bool IsActive { get; set; } = true;

    // Bumped on every order, used for the "popularité" sort.
    public int SoldCount { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Display(Name = "Catégorie")]
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();

    public string MainImageUrl =>
        Images.OrderByDescending(i => i.IsMain).Select(i => i.Url).FirstOrDefault()
        ?? "/images/no-image.svg";
}
