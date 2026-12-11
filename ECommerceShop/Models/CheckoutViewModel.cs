using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ECommerceShop.Models;

public class CheckoutViewModel
{
    [Required(ErrorMessage = "Le nom complet est obligatoire")]
    [Display(Name = "Nom complet")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "L'adresse est obligatoire")]
    [Display(Name = "Adresse")]
    public string Address { get; set; } = "";

    [Required(ErrorMessage = "La ville est obligatoire")]
    [Display(Name = "Ville")]
    public string City { get; set; } = "";

    [Required(ErrorMessage = "Le téléphone est obligatoire")]
    [RegularExpression(@"^[0-9+ ]{8,15}$", ErrorMessage = "Numéro invalide (8 à 15 chiffres)")]
    [Display(Name = "Téléphone")]
    public string Phone { get; set; } = "";

    [ValidateNever]
    public List<CartItem> Items { get; set; } = new();

    [ValidateNever]
    public PromoCode? Promo { get; set; }

    public decimal Subtotal => Items.Sum(i => i.Quantity * (i.Product?.Price ?? 0));
    public decimal Discount => Promo?.DiscountFor(Subtotal) ?? 0;
    public decimal Shipping => ShippingPolicy.Fee(Subtotal - Discount);
    public decimal Total => Subtotal - Discount + Shipping;
}