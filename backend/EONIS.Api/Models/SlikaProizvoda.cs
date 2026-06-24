namespace EONIS.Api.Models;

/// <summary>Jedna slika iz galerije proizvoda. Više slika čini kliznu galeriju uređenu po redosledu.</summary>
public class SlikaProizvoda
{
    public int Id { get; set; }
    public int ProizvodId { get; set; }
    public Proizvod? Proizvod { get; set; }
    public string Url { get; set; } = string.Empty;
    public int Redosled { get; set; }
}
