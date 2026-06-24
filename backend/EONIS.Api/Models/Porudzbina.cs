namespace EONIS.Api.Models;

//Porudžbina korisnika sa svojim stavkama i transakcijom
public class Porudzbina
{
    public int Id { get; set; }

    public int KorisnikId { get; set; }
    public Korisnik? Korisnik { get; set; }

    public StatusPorudzbine Status { get; set; } = StatusPorudzbine.KREIRANA;
    public decimal UkupnaCena { get; set; }
    public string AdresaDostave { get; set; } = string.Empty;
    public DateTime DatumKreiranja { get; set; } = DateTime.UtcNow;
    public string? StripeSessionId { get; set; }

    // Navigacione osobine
    public ICollection<StavkaPorudzbine> Stavke { get; set; } = new List<StavkaPorudzbine>();
    public Transakcija? Transakcija { get; set; }

    //Računa ukupnu cenu kao zbir (jedinična cena × količina) po svim stavkama
    public decimal IzracunajUkupno() => Stavke.Sum(s => s.JedinicnaCena * s.Kolicina);
}
