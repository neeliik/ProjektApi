namespace ProjektApi.DTO;

public class ProjektCreateDto
{
    public string Nazwa { get; set; } = string.Empty;
    public string Opis { get; set; } = string.Empty;
}

public class ProjektUpdateDto
{
    public string Nazwa { get; set; } = string.Empty;
    public string Opis { get; set; } = string.Empty;
}