namespace ECommerceShop.Models;

public static class ShippingPolicy
{
    public const decimal FreeThreshold = 300m;   // livraison offerte dès 300 TND
    public const decimal StandardFee = 8m;

    public static decimal Fee(decimal subtotal) =>
        subtotal == 0 || subtotal >= FreeThreshold ? 0 : StandardFee;
}