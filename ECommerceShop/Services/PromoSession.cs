using ECommerceShop.Data;
using ECommerceShop.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceShop.Services;

/// <summary>Garde en session le code promo appliqué au panier.</summary>
public static class PromoSession
{
    private const string Key = "PromoCode";

    public static void Set(HttpContext http, string code) => http.Session.SetString(Key, code);
    public static void Clear(HttpContext http) => http.Session.Remove(Key);

    /// <summary>
    /// Recharge le code de la session et le revalide pour ce sous-total.
    /// S'il n'est plus valable (expiré, minimum non atteint...), il est retiré et le message est renvoyé.
    /// </summary>
    public static async Task<(PromoCode? Promo, string? Error)> ResolveAsync(HttpContext http, ApplicationDbContext db, decimal subtotal)
    {
        var code = http.Session.GetString(Key);
        if (string.IsNullOrEmpty(code)) return (null, null);

        var promo = await db.PromoCodes.FirstOrDefaultAsync(p => p.Code == code);
        var error = promo == null ? "Ce code promo n'existe plus." : promo.Validate(subtotal);
        if (error != null)
        {
            Clear(http);
            return (null, $"Code « {code} » retiré : {error}");
        }
        return (promo, null);
    }
}
