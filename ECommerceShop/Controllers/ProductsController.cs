using System.Security.Claims;
using ECommerceShop.Data;
using ECommerceShop.Models;
using ECommerceShop.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceShop.Controllers;

public class ProductsController : Controller
{
    private readonly ApplicationDbContext _context;
    private const int PageSize = 8;

    public ProductsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? search, int? categoryId,
        int? minPrice, int? maxPrice, string sort = "popularity", int page = 1)
    {
        var query = _context.Products.Include(p => p.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.Contains(search) || p.Brand.Contains(search));

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        if (minPrice.HasValue)
            query = query.Where(p => p.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(p => p.Price <= maxPrice.Value);

        query = sort switch
        {
            "price_asc" => query.OrderBy(p => p.Price),
            "price_desc" => query.OrderByDescending(p => p.Price),
            "name" => query.OrderBy(p => p.Name),
            "rating" => query.OrderByDescending(p => p.RatingAverage).ThenByDescending(p => p.RatingCount),
            _ => query.OrderByDescending(p => p.Popularity)
        };

        int totalItems = await query.CountAsync();
        int totalPages = (int)Math.Ceiling(totalItems / (double)PageSize);
        page = Math.Clamp(page, 1, Math.Max(totalPages, 1));

        var products = await query
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var vm = new ProductListViewModel
        {
            Products = products,
            Categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync(),
            Search = search,
            CategoryId = categoryId,
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            Sort = sort,
            Page = page,
            TotalPages = totalPages,
            TotalItems = totalItems
        };

        return View(vm);
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null) return NotFound();

        var reviews = await _context.Reviews.Include(r => r.User)
            .Where(r => r.ProductId == id)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        var reviewerIds = reviews.Select(r => r.UserId).ToList();
        ViewBag.Reviews = reviews;
        ViewBag.VerifiedBuyers = (await _context.OrderItems
            .Where(i => i.ProductId == id && i.Order!.Status != OrderStatus.Cancelled && reviewerIds.Contains(i.Order.UserId))
            .Select(i => i.Order!.UserId).Distinct().ToListAsync()).ToHashSet();

        var uid = User.FindFirstValue(ClaimTypes.NameIdentifier);
        ViewBag.MyReview = uid == null ? null : reviews.FirstOrDefault(r => r.UserId == uid);

        return View(product);
    }

    // Ajout ou modification de l'avis du client connecté (un avis par produit)
    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Review(int id, int rating, string? comment)
    {
        if (!await _context.Products.AnyAsync(p => p.Id == id)) return NotFound();

        if (rating < 1 || rating > 5)
        {
            TempData["Error"] = "Choisissez une note entre 1 et 5 étoiles.";
            return RedirectToAction(nameof(Details), new { id });
        }

        comment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim();
        if (comment?.Length > 1000) comment = comment[..1000];

        var uid = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var review = await _context.Reviews.FirstOrDefaultAsync(r => r.ProductId == id && r.UserId == uid);
        if (review == null)
        {
            _context.Reviews.Add(new Review { ProductId = id, UserId = uid, Rating = rating, Comment = comment });
            TempData["Success"] = "Merci pour votre avis !";
        }
        else
        {
            review.Rating = rating;
            review.Comment = comment;
            review.CreatedAt = DateTime.Now;
            TempData["Success"] = "Votre avis a été mis à jour.";
        }
        await _context.SaveChangesAsync();
        await ReviewStats.RefreshAsync(_context, id);

        return Redirect(Url.Action(nameof(Details), new { id }) + "#avis");
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteReview(int id)
    {
        var uid = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var review = await _context.Reviews.FirstOrDefaultAsync(r => r.ProductId == id && r.UserId == uid);
        if (review != null)
        {
            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            await ReviewStats.RefreshAsync(_context, id);
            TempData["Success"] = "Votre avis a été supprimé.";
        }
        return Redirect(Url.Action(nameof(Details), new { id }) + "#avis");
    }
}