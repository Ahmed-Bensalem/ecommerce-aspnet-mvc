using System.ComponentModel.DataAnnotations;
using ECommerce.Web.Models;

namespace ECommerce.Web.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Champ obligatoire")]
    [EmailAddress(ErrorMessage = "Email invalide")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Champ obligatoire")]
    [DataType(DataType.Password)]
    [Display(Name = "Mot de passe")]
    public string Password { get; set; } = "";

    [Display(Name = "Se souvenir de moi")]
    public bool RememberMe { get; set; }
}

public class RegisterViewModel
{
    [Required(ErrorMessage = "Champ obligatoire")]
    [StringLength(100)]
    [Display(Name = "Prénom")]
    public string FirstName { get; set; } = "";

    [Required(ErrorMessage = "Champ obligatoire")]
    [StringLength(100)]
    [Display(Name = "Nom")]
    public string LastName { get; set; } = "";

    [Required(ErrorMessage = "Champ obligatoire")]
    [EmailAddress(ErrorMessage = "Email invalide")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Champ obligatoire")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "6 caractères minimum")]
    [DataType(DataType.Password)]
    [Display(Name = "Mot de passe")]
    public string Password { get; set; } = "";

    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Les mots de passe ne correspondent pas")]
    [Display(Name = "Confirmer le mot de passe")]
    public string ConfirmPassword { get; set; } = "";
}

public class ProfileViewModel
{
    [Required(ErrorMessage = "Champ obligatoire")]
    [StringLength(100)]
    [Display(Name = "Prénom")]
    public string FirstName { get; set; } = "";

    [Required(ErrorMessage = "Champ obligatoire")]
    [StringLength(100)]
    [Display(Name = "Nom")]
    public string LastName { get; set; } = "";

    public string Email { get; set; } = "";

    [Phone(ErrorMessage = "Numéro invalide")]
    [Display(Name = "Téléphone")]
    public string? PhoneNumber { get; set; }

    [StringLength(250)]
    [Display(Name = "Adresse")]
    public string? Address { get; set; }

    [StringLength(100)]
    [Display(Name = "Ville")]
    public string? City { get; set; }

    [StringLength(20)]
    [Display(Name = "Code postal")]
    public string? PostalCode { get; set; }
}

public class ChangePasswordViewModel
{
    [Required(ErrorMessage = "Champ obligatoire")]
    [DataType(DataType.Password)]
    [Display(Name = "Mot de passe actuel")]
    public string CurrentPassword { get; set; } = "";

    [Required(ErrorMessage = "Champ obligatoire")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "6 caractères minimum")]
    [DataType(DataType.Password)]
    [Display(Name = "Nouveau mot de passe")]
    public string NewPassword { get; set; } = "";

    [DataType(DataType.Password)]
    [Compare(nameof(NewPassword), ErrorMessage = "Les mots de passe ne correspondent pas")]
    [Display(Name = "Confirmer")]
    public string ConfirmPassword { get; set; } = "";
}

public class ProfilePageViewModel
{
    public ProfileViewModel Profile { get; set; } = new();
    public List<Order> Orders { get; set; } = new();
}
