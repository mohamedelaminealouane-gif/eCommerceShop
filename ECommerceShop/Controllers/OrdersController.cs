using System.Security.Claims;
using ECommerceShop.Data;
using ECommerceShop.Models;
using ECommerceShop.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceShop.Controllers;

[Authorize]
public class OrdersController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public OrdersController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // Historique des commandes
    public async Task<IActionResult> Index()
    {
        var orders = await _context.Orders
            .Include(o => o.Items)
            .Where(o => o.UserId == UserId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
        return View(orders);
    }

    public async Task<IActionResult> Details(int id)
    {
        var order = await LoadOrder(id);
        if (order == null) return NotFound();
        return View(order);
    }

    public async Task<IActionResult> Confirmation(int id)
    {
        var order = await LoadOrder(id);
        if (order == null) return NotFound();
        return View(order);
    }

    [HttpGet]
    public async Task<IActionResult> Checkout()
    {
        var items = await GetCartItems();
        if (!items.Any())
        {
            TempData["Error"] = "Votre panier est vide.";
            return RedirectToAction("Index", "Cart");
        }

        var user = await _userManager.GetUserAsync(User);
        var vm = new CheckoutViewModel
        {
            FullName = $"{user?.FirstName} {user?.LastName}".Trim(),
            Address = user?.Address ?? "",
            City = user?.City ?? "",
            Phone = user?.PhoneNumberContact ?? user?.PhoneNumber ?? "",
            Items = items
        };
        vm.Promo = await ResolvePromo(vm.Subtotal);
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CheckoutViewModel model)
    {
        var items = await GetCartItems();
        if (!items.Any()) return RedirectToAction("Index", "Cart");

        model.Items = items;
        model.Promo = await ResolvePromo(model.Subtotal);
        if (!ModelState.IsValid) return View(model);

        // Vérification du stock
        foreach (var i in items)
        {
            if (i.Quantity > i.Product!.Stock)
            {
                TempData["Error"] = $"Stock insuffisant pour « {i.Product.Name} » (disponible : {i.Product.Stock}).";
                return RedirectToAction("Index", "Cart");
            }
        }

        var order = new Order
        {
            OrderNumber = await GenerateOrderNumber(),
            OrderDate = DateTime.Now,
            UserId = UserId,
            FullName = model.FullName,
            Address = model.Address,
            City = model.City,
            Phone = model.Phone,
            PromoCode = model.Promo?.Code,
            Discount = model.Discount,
            Total = model.Total,
            Items = items.Select(i => new OrderItem
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                UnitPrice = i.Product!.Price
            }).ToList()
        };

        // Mise à jour du stock et de la popularité
        foreach (var i in items)
        {
            i.Product!.Stock -= i.Quantity;
            i.Product.Popularity += i.Quantity;
        }

        if (model.Promo != null) model.Promo.UsedCount++;

        _context.Orders.Add(order);
        _context.CartItems.RemoveRange(items);
        await _context.SaveChangesAsync();   // tout ou rien
        PromoSession.Clear(HttpContext);

        return RedirectToAction(nameof(Confirmation), new { id = order.Id });
    }

    private async Task<PromoCode?> ResolvePromo(decimal subtotal)
    {
        var (promo, error) = await PromoSession.ResolveAsync(HttpContext, _context, subtotal);
        if (error != null) TempData["Error"] = error;
        return promo;
    }

    private Task<List<CartItem>> GetCartItems() =>
        _context.CartItems.Include(c => c.Product)
            .Where(c => c.UserId == UserId)
            .OrderBy(c => c.Id)
            .ToListAsync();

    private Task<Order?> LoadOrder(int id) =>
        _context.Orders
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == id && o.UserId == UserId);

    private async Task<string> GenerateOrderNumber()
    {
        string number;
        do
        {
            number = $"CMD-{DateTime.Now:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";
        }
        while (await _context.Orders.AnyAsync(o => o.OrderNumber == number));
        return number;
    }
}