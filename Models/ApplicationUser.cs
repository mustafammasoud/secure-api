using Microsoft.AspNetCore.Identity;

namespace SecureAPI.Models;


public class ApplicationUser:IdentityUser
{
    public string FullName  { get; set; } = string.Empty;

}