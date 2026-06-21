namespace EONIS.Api.Models;

/// <summary>
/// Zahtev korisnika da bude obavešten kada proizvod ponovo bude dostupan.
/// (Beleži se interesovanje; admin vidi listu zainteresovanih.)
/// </summary>
public class Obavestenje
{
    public int Id { get; set; }

    public int KorisnikId { get; set; }
    public Korisnik? Korisnik { get; set; }

    public int ProizvodId { get; set; }
    public Proizvod? Proizvod { get; set; }

    public DateTime DatumZahteva { get; set; } = DateTime.UtcNow;
    public bool Obradjeno { get; set; }
}
