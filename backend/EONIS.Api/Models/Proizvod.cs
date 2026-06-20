namespace EONIS.Api.Models;

/// <summary>Proizvod (artikal) u prodaji. KolicinaNaStanju je nosilac biznis logike o lageru.</summary>
public class Proizvod
{
    public int Id { get; set; }
    public string Naziv { get; set; } = string.Empty;
    public string? Opis { get; set; }
    public decimal Cena { get; set; }
    public int KolicinaNaStanju { get; set; }
    public bool Dostupan { get; set; } = true;
    public string? UrlSlike { get; set; }
    public DateTime DatumKreiranja { get; set; } = DateTime.UtcNow;

    // Atributi za filtriranje
    public string? Brend { get; set; }
    public string? OblikOkvira { get; set; }
    public string? Boja { get; set; }
    public string? VrstaStakla { get; set; }

    // Strani ključ ka kategoriji
    public int KategorijaId { get; set; }
    public Kategorija? Kategorija { get; set; }

    // Navigacione osobine
    public ICollection<SlikaProizvoda> Slike { get; set; } = new List<SlikaProizvoda>();
    public ICollection<Korpa> StavkeKorpe { get; set; } = new List<Korpa>();
    public ICollection<StavkaPorudzbine> StavkePorudzbine { get; set; } = new List<StavkaPorudzbine>();
}
