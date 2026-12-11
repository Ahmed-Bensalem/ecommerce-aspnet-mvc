using System.ComponentModel.DataAnnotations;

namespace ECommerce.Web.Models;

public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire")]
    [StringLength(100)]
    [Display(Name = "Nom")]
    public string Name { get; set; } = "";

    [StringLength(500)]
    public string? Description { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
