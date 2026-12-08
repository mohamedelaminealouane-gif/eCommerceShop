using Microsoft.AspNetCore.Identity;

namespace ECommerceShop.Models;

public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? PhoneNumberContact { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}