using Microsoft.AspNetCore.Identity;

namespace MediReserve.Models;

public class AppUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
}
