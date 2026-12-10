namespace ECommerceShop.Models;

public class AdminDashboardViewModel
{
    public decimal Revenue { get; set; }
    public int OrdersCount { get; set; }
    public int PendingCount { get; set; }
    public int CustomersCount { get; set; }
    public List<string> SalesLabels { get; set; } = new();
    public List<decimal> SalesValues { get; set; } = new();
    public List<string> CategoryLabels { get; set; } = new();
    public List<decimal> CategoryValues { get; set; } = new();
    public List<Product> LowStock { get; set; } = new();
    public List<Order> RecentOrders { get; set; } = new();
    public List<(string Name, int Qty)> TopProducts { get; set; } = new();
}

public class CustomerRow
{
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string City { get; set; } = "";
    public int OrdersCount { get; set; }
    public decimal TotalSpent { get; set; }
}