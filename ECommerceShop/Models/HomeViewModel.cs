namespace ECommerceShop.Models;

public class HomeViewModel
{
    public List<Category> Categories { get; set; } = new();
    public List<Product> Featured { get; set; } = new();
    public List<Product> BestSellers { get; set; } = new();
}