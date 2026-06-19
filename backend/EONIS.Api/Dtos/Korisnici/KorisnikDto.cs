using System.ComponentModel.DataAnnotations;
using EONIS.Api.Models;

namespace EONIS.Api.Dtos.Korisnici;

/// <summary>Prikaz korisnika (bez lozinke).</summary>
public class KorisnikDto
{
    public int Id { get; set; }
    public string Ime { get; set; } = string.Empty;
    public string Prezime { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefon { get; set; }
    public string? Adresa { get; set; }
    public Uloga Uloga { get; set; }
    public bool Aktivan { get; set; }
    public DateTime DatumRegistracije { get; set; }
}

/// <summary>Izmena korisnika od strane administratora (uključujući ulogu i status).</summary>
public class IzmeniKorisnikaDto
{
    [Required, MaxLength(100)]
    public string Ime { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Prezime { get; set; } = string.Empty;

    [Phone, MaxLength(30)]
    public string? Telefon { get; set; }

    [MaxLength(300)]
    public string? Adresa { get; set; }

    [Required]
    public Uloga Uloga { get; set; }

    public bool Aktivan { get; set; }
}

/// <summary>Izmena sopstvenog profila (korisnik ne menja email ni ulogu).</summary>
public class IzmeniProfilDto
{
    [Required, MaxLength(100)]
    public string Ime { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Prezime { get; set; } = string.Empty;

    [Phone, MaxLength(30)]
    public string? Telefon { get; set; }

    [MaxLength(300)]
    public string? Adresa { get; set; }
}
