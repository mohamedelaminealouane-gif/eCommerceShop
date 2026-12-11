using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerceShop.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Brand { get; set; } = "";
    public string Description { get; set; } = "";

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }          // en TND

    public string ImageUrl { get; set; } = "";
    public int Popularity { get; set; }
    public int Stock { get; set; }

    // Notes clients (mises à jour à chaque avis)
    public double RatingAverage { get; set; }
    public int RatingCount { get; set; }
    public ICollection<Review> Reviews { get; set; } = new List<Review>();

    public int CategoryId { get; set; }
    public Category? Category { get; set; }
}