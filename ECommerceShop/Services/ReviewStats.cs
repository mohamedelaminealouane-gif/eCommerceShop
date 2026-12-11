using ECommerceShop.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerceShop.Services;

/// <summary>Recalcule la note moyenne et le nombre d'avis stockés sur le produit.</summary>
public static class ReviewStats
{
    public static async Task RefreshAsync(ApplicationDbContext db, int productId)
    {
        var product = await db.Products.FindAsync(productId);
        if (product == null) return;

        var ratings = await db.Reviews.Where(r => r.ProductId == productId).Select(r => r.Rating).ToListAsync();
        product.RatingCount = ratings.Count;
        product.RatingAverage = ratings.Count == 0 ? 0 : Math.Round(ratings.Average(), 1);
        await db.SaveChangesAsync();
    }
}
