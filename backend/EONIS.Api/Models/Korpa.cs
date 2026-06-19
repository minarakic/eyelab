namespace EONIS.Api.Models;

/// <summary>
/// Stavka korpe – jedan red povezuje korisnika i proizvod sa količinom.
/// (Asocijativna tabela između Korisnik i Proizvod.)
/// </summary>
public class Korpa
{
    public int Id { get; set; }

    public int KorisnikId { get; set; }
    public Korisnik? Korisnik { get; set; }

    public int ProizvodId { get; set; }
    public Proizvod? Proizvod { get; set; }

    public int Kolicina { get; set; }
    public DateTime DatumDodavanja { get; set; } = DateTime.UtcNow;
}
