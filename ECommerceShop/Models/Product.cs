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

    public int CategoryId { get; set; }
    public Category? Category { get; set; }
}