namespace EONIS.Api.Models;

/// <summary>Kategorija (vrsta) naočara – npr. sunčane, dioptrijske, sportske.</summary>
public class Kategorija
{
    public int Id { get; set; }
    public string Naziv { get; set; } = string.Empty;
    public string? Opis { get; set; }
    public string? UrlSlike { get; set; }

    // Navigacione osobine
    public ICollection<Proizvod> Proizvodi { get; set; } = new List<Proizvod>();
}
