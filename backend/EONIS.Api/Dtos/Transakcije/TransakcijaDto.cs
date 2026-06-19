using System.ComponentModel.DataAnnotations;
using EONIS.Api.Models;

namespace EONIS.Api.Dtos.Transakcije;

/// <summary>Stavka (proizvod) vezana za transakciju – preko porudžbine.</summary>
public class TransakcijaStavkaDto
{
    public int ProizvodId { get; set; }
    public string NazivProizvoda { get; set; } = string.Empty;
    public int Kolicina { get; set; }
    public decimal JedinicnaCena { get; set; }
    public decimal UkupnaCena => JedinicnaCena * Kolicina;
}

/// <summary>
/// Prikaz transakcije sa svim podacima koje administrator vidi u svom panelu:
/// koji proizvod je kupljen, po kojoj ceni, u kojoj količini i od strane kog kupca.
/// </summary>
public class TransakcijaDto
{
    public int Id { get; set; }
    public int PorudzbinaId { get; set; }
    public decimal Iznos { get; set; }
    public string Valuta { get; set; } = string.Empty;
    public StatusTransakcije Status { get; set; }
    public string? StripePaymentId { get; set; }
    public bool WebhookVerifikovan { get; set; }
    public DateTime DatumPlacanja { get; set; }

    // Podaci o kupcu
    public int KorisnikId { get; set; }
    public string KorisnikEmail { get; set; } = string.Empty;
    public string KupacImePrezime { get; set; } = string.Empty;

    public IEnumerable<TransakcijaStavkaDto> Stavke { get; set; } = Enumerable.Empty<TransakcijaStavkaDto>();
}

/// <summary>Podaci za kreiranje transakcije (ručno; u praksi je kreira Stripe webhook).</summary>
public class KreirajTransakcijuDto
{
    [Required]
    public int PorudzbinaId { get; set; }

    [Range(0, double.MaxValue)]
    public decimal Iznos { get; set; }

    [MaxLength(3)]
    public string Valuta { get; set; } = "rsd";

    [MaxLength(200)]
    public string? StripePaymentId { get; set; }

    public StatusTransakcije Status { get; set; } = StatusTransakcije.NA_CEKANJU;
    public bool WebhookVerifikovan { get; set; }
}

/// <summary>Izmena statusa transakcije.</summary>
public class IzmeniStatusTransakcijeDto
{
    [Required]
    public StatusTransakcije Status { get; set; }
}
