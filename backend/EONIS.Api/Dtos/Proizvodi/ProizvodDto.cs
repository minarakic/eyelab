using System.ComponentModel.DataAnnotations;

namespace EONIS.Api.Dtos.Proizvodi;

/// <summary>Prikaz proizvoda.</summary>
public class ProizvodDto
{
    public int Id { get; set; }
    public string Naziv { get; set; } = string.Empty;
    public string? Opis { get; set; }
    public decimal Cena { get; set; }
    public int KolicinaNaStanju { get; set; }
    public bool Dostupan { get; set; }
    public string? UrlSlike { get; set; }
    public DateTime DatumKreiranja { get; set; }
    public int KategorijaId { get; set; }
    public string? KategorijaNaziv { get; set; }
}

/// <summary>Podaci za kreiranje/izmenu proizvoda.</summary>
public class SacuvajProizvodDto
{
    [Required, MaxLength(200)]
    public string Naziv { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Opis { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Cena ne može biti negativna.")]
    public decimal Cena { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Količina na stanju ne može biti negativna.")]
    public int KolicinaNaStanju { get; set; }

    public bool Dostupan { get; set; } = true;

    [MaxLength(500)]
    public string? UrlSlike { get; set; }

    [Required]
    public int KategorijaId { get; set; }
}
