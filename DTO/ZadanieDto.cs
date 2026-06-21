namespace ProjektApi.DTO;

public class ZadanieCreateDto
{
    public string Nazwa { get; set; } = string.Empty;

    public int ProjektId { get; set; }

    public string? UserId { get; set; }
}

public class ZadanieUpdateDto
{
    public string Nazwa { get; set; } = string.Empty;

    public bool Wykonane { get; set; }

    public string? UserId { get; set; }
}