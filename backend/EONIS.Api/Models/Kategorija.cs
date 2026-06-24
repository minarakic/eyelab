namespace EONIS.Api.Models;

//Kategorija naocara
public class Kategorija
{
    public int Id { get; set; }
    public string Naziv { get; set; } = string.Empty;
    public string? Opis { get; set; }
    public string? UrlSlike { get; set; }

    // Navigacione osobine
    public ICollection<Proizvod> Proizvodi { get; set; } = new List<Proizvod>();
}
