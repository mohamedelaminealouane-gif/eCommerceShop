using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ECommerceShop.Models;

public class ProfileViewModel
{
    public string? Email { get; set; }

    [Required(ErrorMessage = "Le prénom est obligatoire")]
    [Display(Name = "Prénom")]
    public string? FirstName { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire")]
    [Display(Name = "Nom")]
    public string? LastName { get; set; }

    [Display(Name = "Téléphone")]
    public string? PhoneNumberContact { get; set; }

    [Display(Name = "Adresse")]
    public string? Address { get; set; }

    [Display(Name = "Ville")]
    public string? City { get; set; }

    [ValidateNever]
    public List<Order> RecentOrders { get; set; } = new();
}