using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerceShop.Models;

public class Order
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = "";     // e.g. CMD-20261202-4831
    public DateTime OrderDate { get; set; } = DateTime.Now;
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }

    // Shipping info
    public string FullName { get; set; } = "";
    public string Address { get; set; } = "";
    public string City { get; set; } = "";
    public string Phone { get; set; } = "";

    // Code promo appliqué (le cas échéant)
    public string? PromoCode { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Discount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Total { get; set; }

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}