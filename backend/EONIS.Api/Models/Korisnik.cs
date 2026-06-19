namespace EONIS.Api.Models;

/// <summary>
/// Korisnik sistema. Uloga (ADMIN/CUSTOMER) je nosilac RBAC autorizacije –
/// administrator je korisnik sa ulogom ADMIN (specijalizacija sa dijagrama klasa).
/// </summary>
public class Korisnik
{
    public int Id { get; set; }
    public string Ime { get; set; } = string.Empty;
    public string Prezime { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string LozinkaHash { get; set; } = string.Empty;
    public string? Telefon { get; set; }
    public string? Adresa { get; set; }
    public Uloga Uloga { get; set; } = Uloga.CUSTOMER;
    public bool Aktivan { get; set; } = true;
    public DateTime DatumRegistracije { get; set; } = DateTime.UtcNow;

    // Navigacione osobine
    public ICollection<Korpa> StavkeKorpe { get; set; } = new List<Korpa>();
    public ICollection<Porudzbina> Porudzbine { get; set; } = new List<Porudzbina>();
}
