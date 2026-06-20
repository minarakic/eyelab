namespace EONIS.Api.Models;

/// <summary>Jedna slika proizvoda. Više slika čini galeriju / set za 360° prikaz (redosled određuje raspored).</summary>
public class SlikaProizvoda
{
    public int Id { get; set; }
    public int ProizvodId { get; set; }
    public Proizvod? Proizvod { get; set; }
    public string Url { get; set; } = string.Empty;
    public int Redosled { get; set; }
}
