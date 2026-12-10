namespace ECommerceShop.Models;

public enum OrderStatus { Pending, Shipped, Delivered, Cancelled }

public static class OrderStatusExtensions
{
    public static string Label(this OrderStatus s) => s switch
    {
        OrderStatus.Pending => "En attente",
        OrderStatus.Shipped => "Expédiée",
        OrderStatus.Delivered => "Livrée",
        _ => "Annulée"
    };

    public static string Badge(this OrderStatus s) => s switch
    {
        OrderStatus.Pending => "bg-warning text-dark",
        OrderStatus.Shipped => "bg-info text-dark",
        OrderStatus.Delivered => "bg-success",
        _ => "bg-danger"
    };
}