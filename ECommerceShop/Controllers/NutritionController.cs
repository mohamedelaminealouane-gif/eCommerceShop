using ECommerceShop.Data;
using ECommerceShop.Models;
using ECommerceShop.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceShop.Controllers;

public class NutritionController : Controller
{
    private readonly ApplicationDbContext _context;
    public NutritionController(ApplicationDbContext context) => _context = context;

    [HttpGet]
    public IActionResult Index() => View(new NutritionViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(NutritionViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        model.Result = NutritionCalculator.Compute(model);

        var products = await _context.Products.Include(p => p.Category).ToListAsync();
        foreach (var (keyword, reason) in NutritionCalculator.Picks[model.Goal])
        {
            var match = products
                .Where(p => p.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(p => p.Stock > 0).ThenByDescending(p => p.Popularity)
                .FirstOrDefault();
            if (match != null && model.Recommendations.All(r => r.Product.Id != match.Id))
                model.Recommendations.Add(new ProductRecommendation { Product = match, Reason = reason });
        }

        return View(model);
    }
}
