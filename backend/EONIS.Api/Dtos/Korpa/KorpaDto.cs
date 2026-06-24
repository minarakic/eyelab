using System.ComponentModel.DataAnnotations;

namespace EONIS.Api.Dtos.Korpa;

//Jedna stavka u korpi sa podacima o proizvodu
public class StavkaKorpeDto
{
    public int Id { get; set; }
    public int ProizvodId { get; set; }
    public string NazivProizvoda { get; set; } = string.Empty;
    public decimal Cena { get; set; }
    public int Kolicina { get; set; }
    public string? UrlSlike { get; set; }
    public int KolicinaNaStanju { get; set; }
    public decimal UkupnaCenaStavke => Cena * Kolicina;
}

//Sadržaj korpe korisnika
public class KorpaDto
{
    public IEnumerable<StavkaKorpeDto> Stavke { get; set; } = Enumerable.Empty<StavkaKorpeDto>();
    public int UkupnoStavki { get; set; }
    public decimal UkupnaCena { get; set; }
}

//Dodavanje proizvoda u korpu
public class DodajUKorpuDto
{
    [Required]
    public int ProizvodId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Količina mora biti najmanje 1.")]
    public int Kolicina { get; set; } = 1;
}

//Izmena količine postojeće stavke korpe
public class IzmeniKolicinuDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Količina mora biti najmanje 1.")]
    public int Kolicina { get; set; }
}
