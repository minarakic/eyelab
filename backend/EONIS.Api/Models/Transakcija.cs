namespace EONIS.Api.Models;

//Plaćanje povezano sa porudžbinom, sa podacima iz Stripe-a
public class Transakcija
{
    public int Id { get; set; }

    public int PorudzbinaId { get; set; }
    public Porudzbina? Porudzbina { get; set; }

    public string? StripePaymentId { get; set; }
    public decimal Iznos { get; set; }
    public string Valuta { get; set; } = "rsd";
    public StatusTransakcije Status { get; set; } = StatusTransakcije.NA_CEKANJU;
    public bool WebhookVerifikovan { get; set; }
    public DateTime DatumPlacanja { get; set; } = DateTime.UtcNow;
}
