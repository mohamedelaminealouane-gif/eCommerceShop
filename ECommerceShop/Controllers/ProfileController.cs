using ECommerceShop.Data;
using ECommerceShop.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceShop.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _context;

    public ProfileController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        return View(new ProfileViewModel
        {
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            PhoneNumberContact = user.PhoneNumberContact,
            Address = user.Address,
            City = user.City,
            RecentOrders = await RecentOrders(user.Id)
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ProfileViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        if (!ModelState.IsValid)
        {
            model.Email = user.Email;
            model.RecentOrders = await RecentOrders(user.Id);
            return View(model);
        }

        user.FirstName = model.FirstName!.Trim();
        user.LastName = model.LastName!.Trim();
        user.PhoneNumberContact = model.PhoneNumberContact;
        user.Address = model.Address;
        user.City = model.City;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
            model.Email = user.Email;
            model.RecentOrders = await RecentOrders(user.Id);
            return View(model);
        }

        TempData["Success"] = "Vos informations ont été mises à jour.";
        return RedirectToAction(nameof(Index));
    }

    private Task<List<Order>> RecentOrders(string userId) =>
        _context.Orders.Include(o => o.Items)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderDate)
            .Take(5)
            .ToListAsync();
}