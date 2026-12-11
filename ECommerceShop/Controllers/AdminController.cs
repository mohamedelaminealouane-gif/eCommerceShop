using System.Text;
using ECommerceShop.Data;
using ECommerceShop.Models;
using ECommerceShop.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceShop.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;
    public const int LowStockLimit = 10;

    public AdminController(ApplicationDbContext context) => _context = context;

    // ===== Dashboard =====
    public async Task<IActionResult> Index()
    {
        var valid = _context.Orders.Where(o => o.Status != OrderStatus.Cancelled);

        var since = DateTime.Today.AddDays(-6);
        var recent = await valid.Where(o => o.OrderDate >= since)
            .Select(o => new { o.OrderDate, o.Total }).ToListAsync();

        var vm = new AdminDashboardViewModel
        {
            Revenue = await valid.SumAsync(o => (decimal?)o.Total) ?? 0,
            OrdersCount = await _context.Orders.CountAsync(),
            PendingCount = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Pending),
            CustomersCount = await _context.Users.CountAsync(),
            LowStock = await _context.Products.Include(p => p.Category)
                .Where(p => p.Stock <= LowStockLimit).OrderBy(p => p.Stock).Take(8).ToListAsync(),
            RecentOrders = await _context.Orders.Include(o => o.Items)
                .OrderByDescending(o => o.OrderDate).Take(6).ToListAsync()
        };

        for (int i = 0; i < 7; i++)
        {
            var day = since.AddDays(i);
            vm.SalesLabels.Add(day.ToString("dd/MM"));
            vm.SalesValues.Add(recent.Where(o => o.OrderDate.Date == day).Sum(o => o.Total));
        }

        var items = _context.OrderItems.Where(i => i.Order!.Status != OrderStatus.Cancelled);

        var byCat = await items.GroupBy(i => i.Product!.Category!.Name)
            .Select(g => new { Name = g.Key, Total = g.Sum(x => x.Quantity * x.UnitPrice) })
            .ToListAsync();
        vm.CategoryLabels = byCat.Select(c => c.Name).ToList();
        vm.CategoryValues = byCat.Select(c => c.Total).ToList();

        var top = await items.GroupBy(i => i.Product!.Name)
            .Select(g => new { Name = g.Key, Qty = g.Sum(x => x.Quantity) })
            .OrderByDescending(x => x.Qty).Take(5).ToListAsync();
        vm.TopProducts = top.Select(t => (t.Name, t.Qty)).ToList();

        return View(vm);
    }

    // ===== Commandes =====
    public async Task<IActionResult> Orders(string? search, OrderStatus? status)
    {
        var q = _context.Orders.Include(o => o.Items).AsQueryable();
        if (status.HasValue) q = q.Where(o => o.Status == status.Value);
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(o => o.OrderNumber.Contains(search) || o.FullName.Contains(search) || o.Phone.Contains(search));

        ViewBag.Search = search;
        ViewBag.Status = status;
        return View(await q.OrderByDescending(o => o.OrderDate).ToListAsync());
    }

    public async Task<IActionResult> OrderDetails(int id)
    {
        var order = await _context.Orders.Include(o => o.User)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == id);
        return order == null ? NotFound() : View(order);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, OrderStatus status)
    {
        var order = await _context.Orders.Include(o => o.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();

        // Annulation : on remet les produits en stock
        if (status == OrderStatus.Cancelled && order.Status != OrderStatus.Cancelled)
            foreach (var i in order.Items) i.Product!.Stock += i.Quantity;

        // Réactivation d'une commande annulée : on reprend le stock
        if (order.Status == OrderStatus.Cancelled && status != OrderStatus.Cancelled)
            foreach (var i in order.Items) i.Product!.Stock = Math.Max(0, i.Product.Stock - i.Quantity);

        order.Status = status;
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Commande {order.OrderNumber} : statut « {status.Label()} ».";
        return RedirectToAction(nameof(OrderDetails), new { id });
    }

    public async Task<IActionResult> ExportOrders()
    {
        var orders = await _context.Orders.Include(o => o.Items)
            .OrderByDescending(o => o.OrderDate).ToListAsync();

        var sb = new StringBuilder("Numero;Date;Client;Telephone;Ville;Articles;Total TND;Statut\n");
        foreach (var o in orders)
            sb.AppendLine($"{o.OrderNumber};{o.OrderDate:dd/MM/yyyy HH:mm};{o.FullName};{o.Phone};{o.City};{o.Items.Sum(i => i.Quantity)};{o.Total:0.00};{o.Status.Label()}");

        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        return File(bytes, "text/csv", $"commandes-{DateTime.Now:yyyyMMdd}.csv");
    }

    // ===== Clients =====
    public async Task<IActionResult> Customers()
    {
        var users = await _context.Users.ToListAsync();
        var stats = await _context.Orders.Where(o => o.Status != OrderStatus.Cancelled)
            .GroupBy(o => o.UserId)
            .Select(g => new { UserId = g.Key, Count = g.Count(), Total = g.Sum(o => o.Total) })
            .ToListAsync();

        var rows = users.Select(u =>
        {
            var s = stats.FirstOrDefault(x => x.UserId == u.Id);
            return new CustomerRow
            {
                Name = $"{u.FirstName} {u.LastName}".Trim(),
                Email = u.Email ?? "",
                Phone = u.PhoneNumberContact ?? u.PhoneNumber ?? "",
                City = u.City ?? "",
                OrdersCount = s?.Count ?? 0,
                TotalSpent = s?.Total ?? 0
            };
        }).OrderByDescending(r => r.TotalSpent).ToList();

        return View(rows);
    }

    // ===== Stock =====
    public async Task<IActionResult> Products(bool lowOnly = false)
    {
        var q = _context.Products.Include(p => p.Category).AsQueryable();
        if (lowOnly) q = q.Where(p => p.Stock <= LowStockLimit);
        ViewBag.LowOnly = lowOnly;
        return View(await q.OrderBy(p => p.Stock).ThenBy(p => p.Name).ToListAsync());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStock(int id, int stock)
    {
        var p = await _context.Products.FindAsync(id);
        if (p == null) return NotFound();
        p.Stock = Math.Max(0, stock);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Stock de « {p.Name} » mis à jour : {p.Stock}.";
        return RedirectToAction(nameof(Products));
    }

    // ===== Codes promo =====
    public async Task<IActionResult> Promos()
    {
        ViewBag.Promos = await _context.PromoCodes.OrderByDescending(p => p.Id).ToListAsync();
        return View(new PromoCode { Value = 10 });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Promos(PromoCode model)
    {
        model.Code = (model.Code ?? "").Trim().ToUpperInvariant();
        if (model.Type == DiscountType.Percentage && model.Value > 100)
            ModelState.AddModelError(nameof(model.Value), "Un pourcentage ne peut pas dépasser 100 %.");
        if (await _context.PromoCodes.AnyAsync(p => p.Code == model.Code))
            ModelState.AddModelError(nameof(model.Code), "Ce code existe déjà.");

        if (!ModelState.IsValid)
        {
            ViewBag.Promos = await _context.PromoCodes.OrderByDescending(p => p.Id).ToListAsync();
            return View(model);
        }

        model.Id = 0;
        model.UsedCount = 0;
        _context.PromoCodes.Add(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Code promo « {model.Code} » créé ({model.Label}).";
        return RedirectToAction(nameof(Promos));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> TogglePromo(int id)
    {
        var promo = await _context.PromoCodes.FindAsync(id);
        if (promo == null) return NotFound();
        promo.IsActive = !promo.IsActive;
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Code « {promo.Code} » {(promo.IsActive ? "activé" : "désactivé")}.";
        return RedirectToAction(nameof(Promos));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePromo(int id)
    {
        var promo = await _context.PromoCodes.FindAsync(id);
        if (promo == null) return NotFound();
        _context.PromoCodes.Remove(promo);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Code « {promo.Code} » supprimé.";
        return RedirectToAction(nameof(Promos));
    }

    // ===== Avis clients =====
    public async Task<IActionResult> Reviews()
    {
        var reviews = await _context.Reviews.Include(r => r.Product).Include(r => r.User)
            .OrderByDescending(r => r.CreatedAt).ToListAsync();
        return View(reviews);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteReview(int id)
    {
        var review = await _context.Reviews.FindAsync(id);
        if (review == null) return NotFound();
        _context.Reviews.Remove(review);
        await _context.SaveChangesAsync();
        await ReviewStats.RefreshAsync(_context, review.ProductId);
        TempData["Success"] = "Avis supprimé.";
        return RedirectToAction(nameof(Reviews));
    }
}