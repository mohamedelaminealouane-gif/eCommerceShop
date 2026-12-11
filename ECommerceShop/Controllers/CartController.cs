using System.Security.Claims;
using ECommerceShop.Data;
using ECommerceShop.Models;
using ECommerceShop.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceShop.Controllers;

public class CartController : Controller
{
    private readonly ApplicationDbContext _context;
    public CartController(ApplicationDbContext context) => _context = context;

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [Authorize]
    public async Task<IActionResult> Index()
    {
        var items = await _context.CartItems
            .Include(c => c.Product).ThenInclude(p => p!.Category)
            .Where(c => c.UserId == UserId)
            .OrderBy(c => c.Id)
            .ToListAsync();

        var subtotal = items.Sum(i => i.Quantity * i.Product!.Price);
        var (promo, promoError) = await PromoSession.ResolveAsync(HttpContext, _context, subtotal);
        if (promoError != null && items.Any()) TempData["Error"] = promoError;
        ViewBag.Promo = promo;
        return View(items);
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ApplyPromo(string? code)
    {
        code = code?.Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(code))
        {
            TempData["Error"] = "Saisissez un code promo.";
            return RedirectToAction(nameof(Index));
        }

        var subtotal = await _context.CartItems.Where(c => c.UserId == UserId)
            .SumAsync(c => (decimal?)c.Quantity * c.Product!.Price) ?? 0;
        var promo = await _context.PromoCodes.FirstOrDefaultAsync(p => p.Code == code);
        var error = promo == null ? "Code promo invalide." : promo.Validate(subtotal);

        if (error != null)
        {
            TempData["Error"] = error;
        }
        else
        {
            PromoSession.Set(HttpContext, promo!.Code);
            TempData["Success"] = $"Code « {promo.Code} » appliqué : {promo.Label}.";
        }
        return RedirectToAction(nameof(Index));
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public IActionResult RemovePromo()
    {
        PromoSession.Clear(HttpContext);
        TempData["Success"] = "Code promo retiré.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId, int quantity = 1, string? returnUrl = null)
    {
        // Visiteur non connecté : on l'envoie se connecter, puis retour sur la page
        if (User.Identity?.IsAuthenticated != true)
        {
            var back = Url.IsLocalUrl(returnUrl) ? returnUrl! : "/Products";
            return Redirect($"/Identity/Account/Login?returnUrl={Uri.EscapeDataString(back)}");
        }

        var product = await _context.Products.FindAsync(productId);
        if (product == null) return NotFound();

        if (product.Stock <= 0)
        {
            TempData["Error"] = "Ce produit est en rupture de stock.";
            return RedirectBack(returnUrl);
        }

        quantity = Math.Max(1, quantity);
        var item = await _context.CartItems
            .FirstOrDefaultAsync(c => c.UserId == UserId && c.ProductId == productId);

        int newQty = (item?.Quantity ?? 0) + quantity;
        if (newQty > product.Stock)
        {
            newQty = product.Stock;
            TempData["Error"] = $"Stock limité : {product.Stock} unité(s) maximum pour « {product.Name} ».";
        }
        else
        {
            TempData["Success"] = $"« {product.Name} » ajouté au panier.";
        }

        if (item == null)
            _context.CartItems.Add(new CartItem { UserId = UserId, ProductId = productId, Quantity = newQty });
        else
            item.Quantity = newQty;

        await _context.SaveChangesAsync();
        return RedirectBack(returnUrl);
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, int quantity)
    {
        var item = await _context.CartItems.Include(c => c.Product)
            .FirstOrDefaultAsync(c => c.Id == id && c.UserId == UserId);
        if (item == null) return NotFound();

        if (quantity <= 0)
        {
            _context.CartItems.Remove(item);
        }
        else if (quantity > item.Product!.Stock)
        {
            item.Quantity = item.Product.Stock;
            TempData["Error"] = $"Stock limité : {item.Product.Stock} unité(s) maximum pour « {item.Product.Name} ».";
        }
        else
        {
            item.Quantity = quantity;
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int id)
    {
        var item = await _context.CartItems.FirstOrDefaultAsync(c => c.Id == id && c.UserId == UserId);
        if (item != null)
        {
            _context.CartItems.Remove(item);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Article supprimé du panier.";
        }
        return RedirectToAction(nameof(Index));
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Clear()
    {
        var items = _context.CartItems.Where(c => c.UserId == UserId);
        _context.CartItems.RemoveRange(items);
        await _context.SaveChangesAsync();
        PromoSession.Clear(HttpContext);
        return RedirectToAction(nameof(Index));
    }

    private IActionResult RedirectBack(string? returnUrl) =>
        Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl!) : RedirectToAction("Index", "Products");
}