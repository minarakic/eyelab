using System.ComponentModel.DataAnnotations;

namespace EONIS.Api.Dtos.Kategorije;

/// <summary>Prikaz kategorije.</summary>
public class KategorijaDto
{
    public int Id { get; set; }
    public string Naziv { get; set; } = string.Empty;
    public string? Opis { get; set; }
    public string? UrlSlike { get; set; }
    public int BrojProizvoda { get; set; }
}

/// <summary>Podaci za kreiranje/izmenu kategorije.</summary>
public class SacuvajKategorijuDto
{
    [Required, MaxLength(100)]
    public string Naziv { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Opis { get; set; }

    [MaxLength(500)]
    public string? UrlSlike { get; set; }
}
