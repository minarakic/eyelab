using System.ComponentModel.DataAnnotations;
using EONIS.Api.Models;

namespace EONIS.Api.Dtos.Porudzbine;

/// <summary>Stavka porudžbine (sa „zamrznutom“ jediničnom cenom).</summary>
public class StavkaPorudzbineDto
{
    public int ProizvodId { get; set; }
    public string NazivProizvoda { get; set; } = string.Empty;
    public int Kolicina { get; set; }
    public decimal JedinicnaCena { get; set; }
    public decimal UkupnaCena => JedinicnaCena * Kolicina;
}

/// <summary>Prikaz porudžbine.</summary>
public class PorudzbinaDto
{
    public int Id { get; set; }
    public DateTime DatumKreiranja { get; set; }
    public StatusPorudzbine Status { get; set; }
    public decimal UkupnaCena { get; set; }
    public string AdresaDostave { get; set; } = string.Empty;
    public int KorisnikId { get; set; }
    public string? KorisnikEmail { get; set; }
    public IEnumerable<StavkaPorudzbineDto> Stavke { get; set; } = Enumerable.Empty<StavkaPorudzbineDto>();
}

/// <summary>Kreiranje porudžbine iz korpe – potrebna je samo adresa dostave.</summary>
public class KreirajPorudzbinuDto
{
    [Required, MaxLength(300)]
    public string AdresaDostave { get; set; } = string.Empty;
}

/// <summary>Izmena statusa porudžbine (admin).</summary>
public class IzmeniStatusDto
{
    [Required]
    public StatusPorudzbine Status { get; set; }
}
