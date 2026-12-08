namespace ECommerceShop.Models;

public class ProductListViewModel
{
    public List<Product> Products { get; set; } = new();
    public List<Category> Categories { get; set; } = new();

    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public int? MinPrice { get; set; }
    public int? MaxPrice { get; set; }
    public string Sort { get; set; } = "popularity";

    public int Page { get; set; } = 1;
    public int TotalPages { get; set; }
    public int TotalItems { get; set; }
}