
using Microsoft.AspNetCore.Identity;

namespace FishingUniProject.Models;

public class AppUser : IdentityUser
{
    public string Fullname { get; set; }
}
