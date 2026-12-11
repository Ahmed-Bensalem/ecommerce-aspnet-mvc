using System.ComponentModel.DataAnnotations;
using ECommerce.Web.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ECommerce.Web.ViewModels;

public class CheckoutViewModel
{
    [Required(ErrorMessage = "Champ obligatoire")]
    [StringLength(150)]
    [Display(Name = "Nom complet")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Champ obligatoire")]
    [Phone(ErrorMessage = "Numéro invalide")]
    [Display(Name = "Téléphone")]
    public string Phone { get; set; } = "";

    [Required(ErrorMessage = "Champ obligatoire")]
    [StringLength(250)]
    [Display(Name = "Adresse")]
    public string Address { get; set; } = "";

    [Required(ErrorMessage = "Champ obligatoire")]
    [StringLength(100)]
    [Display(Name = "Ville")]
    public string City { get; set; } = "";

    [Required(ErrorMessage = "Champ obligatoire")]
    [StringLength(20)]
    [Display(Name = "Code postal")]
    public string PostalCode { get; set; } = "";

    [Display(Name = "Paiement")]
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.CashOnDelivery;

    // Display-only, filled by the controller. Not posted back.
    [ValidateNever]
    public Cart Cart { get; set; } = null!;

    [ValidateNever]
    public decimal ShippingCost { get; set; }

    [ValidateNever]
    public decimal Total => (Cart?.Total ?? 0) + ShippingCost;
}
