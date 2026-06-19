namespace EONIS.Api.Dtos.Auth;

/// <summary>Odgovor nakon uspešne registracije/prijave – sadrži JWT token i osnovne podatke.</summary>
public class AuthOdgovorDto
{
    public int KorisnikId { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime IstekTokena { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Ime { get; set; } = string.Empty;
    public string Prezime { get; set; } = string.Empty;
    public string Uloga { get; set; } = string.Empty;
}
