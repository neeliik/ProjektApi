using Microsoft.AspNetCore.Identity;

namespace ProjektApi.Models;

public class ApplicationUser : IdentityUser
{
    public ICollection<Projekt> Projekty { get; set; } = new List<Projekt>();
}