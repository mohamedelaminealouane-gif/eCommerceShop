using System.Diagnostics;
using ECommerceShop.Data;
using ECommerceShop.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceShop.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;
    public HomeController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var vm = new HomeViewModel
        {
            Categories = await _context.Categories.OrderBy(c => c.Id).ToListAsync(),
            Featured = await _context.Products.Include(p => p.Category)
                .Where(p => p.Category!.Name != "Compléments alimentaires")
                .OrderByDescending(p => p.Popularity).Take(5).ToListAsync(),
            BestSellers = await _context.Products.Include(p => p.Category)
                .OrderByDescending(p => p.Popularity).Take(4).ToListAsync()
        };
        return View(vm);
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}