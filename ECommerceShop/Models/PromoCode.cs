using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerceShop.Models;

public enum DiscountType { Percentage, FixedAmount }

public class PromoCode
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le code est obligatoire")]
    [MaxLength(30)]
    [RegularExpression(@"^[A-Za-z0-9_-]{3,30}$", ErrorMessage = "3 à 30 caractères : lettres, chiffres, - ou _")]
    [Display(Name = "Code")]
    public string Code { get; set; } = "";

    [Display(Name = "Type de remise")]
    public DiscountType Type { get; set; } = DiscountType.Percentage;

    [Range(0.01, 100000, ErrorMessage = "La valeur doit être positive")]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Valeur")]
    public decimal Value { get; set; }

    [Range(0, 100000)]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Montant minimum (TND)")]
    public decimal MinOrderAmount { get; set; }

    [Display(Name = "Expire le")]
    [DataType(DataType.Date)]
    public DateTime? ExpiresAt { get; set; }

    [Range(1, 1000000, ErrorMessage = "Nombre d'utilisations invalide")]
    [Display(Name = "Utilisations max")]
    public int? MaxUses { get; set; }

    public int UsedCount { get; set; }

    [Display(Name = "Actif")]
    public bool IsActive { get; set; } = true;

    public string Label => Type == DiscountType.Percentage ? $"-{Value:0.##} %" : $"-{Value:0.00} TND";

    /// <summary>Renvoie null si le code est utilisable sur ce sous-total, sinon le message d'erreur.</summary>
    public string? Validate(decimal subtotal)
    {
        if (!IsActive) return "Ce code promo n'est plus actif.";
        if (ExpiresAt.HasValue && ExpiresAt.Value.Date < DateTime.Today) return "Ce code promo a expiré.";
        if (MaxUses.HasValue && UsedCount >= MaxUses.Value) return "Ce code promo a atteint sa limite d'utilisation.";
        if (subtotal < MinOrderAmount) return $"Ce code est valable dès {MinOrderAmount:0.00} TND d'achat.";
        return null;
    }

    public decimal DiscountFor(decimal subtotal)
    {
        var d = Type == DiscountType.Percentage ? Math.Round(subtotal * Value / 100m, 2) : Value;
        return Math.Min(d, subtotal);
    }
}
