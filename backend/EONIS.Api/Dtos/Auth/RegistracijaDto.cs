using System.ComponentModel.DataAnnotations;

namespace EONIS.Api.Dtos.Auth;

/// <summary>Podaci za registraciju novog korisnika (uloga CUSTOMER).</summary>
public class RegistracijaDto
{
    [Required, MaxLength(100)]
    public string Ime { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Prezime { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6), MaxLength(100)]
    public string Lozinka { get; set; } = string.Empty;

    [Phone, MaxLength(30)]
    public string? Telefon { get; set; }

    [MaxLength(300)]
    public string? Adresa { get; set; }
}
