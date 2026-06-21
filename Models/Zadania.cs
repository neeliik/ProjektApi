namespace ProjektApi.Models;

public class Zadanie
{
    public int Id { get; set; }

    public string Nazwa { get; set; } = string.Empty;

    public bool Wykonane { get; set; }

    public int ProjektId { get; set; }

    public Projekt? Projekt { get; set; }

    public string? UserId { get; set; }

    public ApplicationUser? User { get; set; }
}