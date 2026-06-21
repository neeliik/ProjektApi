namespace ProjektApi.Models;

public class Projekt
{
    public int Id { get; set; }

    public string Nazwa { get; set; } = string.Empty;

    public string Opis { get; set; } = string.Empty;

    public string OwnerId { get; set; } = string.Empty;

    public ApplicationUser? Owner { get; set; }

    public ICollection<Zadanie> Zadania { get; set; } = new List<Zadanie>();
}