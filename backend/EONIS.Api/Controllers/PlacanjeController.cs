using System.Security.Claims;
using EONIS.Api.Data;
using EONIS.Api.Dtos.Porudzbine;
using EONIS.Api.Exceptions;
using EONIS.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stripe;
using Stripe.Checkout;

namespace EONIS.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PlacanjeController : ControllerBase
{
    private readonly EonisDbContext _db;
    private readonly IConfiguration _config;
    private readonly ILogger<PlacanjeController> _logger;

    public PlacanjeController(EonisDbContext db, IConfiguration config, ILogger<PlacanjeController> logger)
    {
        _db = db;
        _config = config;
        _logger = logger;
    }

    private int KorisnikId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>
    /// Kreira porudžbinu (status KREIRANA) iz korpe i otvara Stripe Checkout sesiju.
    /// Stanje na lageru se NE umanjuje ovde – to se radi tek po potvrđenoj uplati (webhook).
    /// </summary>
    [Authorize(Roles = "CUSTOMER")]
    [HttpPost("checkout")]
    public async Task<ActionResult<object>> Checkout(KreirajPorudzbinuDto dto)
    {
        var secret = _config["Stripe:SecretKey"];
        if (string.IsNullOrWhiteSpace(secret))
            throw new BusinessException("Stripe nije konfigurisan. Unesite Stripe:SecretKey u appsettings.json.");

        var stavkeKorpe = await _db.Korpa
            .Include(s => s.Proizvod)
            .Where(s => s.KorisnikId == KorisnikId)
            .ToListAsync();

        if (stavkeKorpe.Count == 0)
            throw new BusinessException("Korpa je prazna – nije moguće pokrenuti plaćanje.");

        foreach (var sk in stavkeKorpe)
        {
            if (!sk.Proizvod!.Dostupan || sk.Kolicina > sk.Proizvod.KolicinaNaStanju)
                throw new BusinessException(
                    $"Proizvod '{sk.Proizvod!.Naziv}' nije dostupan u traženoj količini.");
        }

        // Kreiranje porudžbine (bez umanjenja lagera – to ide na webhook)
        var porudzbina = new Porudzbina
        {
            KorisnikId = KorisnikId,
            AdresaDostave = dto.AdresaDostave.Trim(),
            Status = StatusPorudzbine.KREIRANA,
            Stavke = stavkeKorpe.Select(sk => new StavkaPorudzbine
            {
                ProizvodId = sk.ProizvodId,
                Kolicina = sk.Kolicina,
                JedinicnaCena = sk.Proizvod!.Cena
            }).ToList()
        };
        porudzbina.UkupnaCena = porudzbina.Stavke.Sum(s => s.JedinicnaCena * s.Kolicina);
        _db.Porudzbine.Add(porudzbina);
        await _db.SaveChangesAsync();

        // Stripe Checkout sesija
        StripeConfiguration.ApiKey = secret;
        var valuta = _config["Stripe:Currency"] ?? "rsd";
        var options = new SessionCreateOptions
        {
            Mode = "payment",
            SuccessUrl = (_config["Stripe:SuccessUrl"] ?? "http://localhost:4200/placanje/uspeh")
                + "?session_id={CHECKOUT_SESSION_ID}",
            CancelUrl = _config["Stripe:CancelUrl"] ?? "http://localhost:4200/placanje/otkazano",
            LineItems = porudzbina.Stavke.Select(s => new SessionLineItemOptions
            {
                Quantity = s.Kolicina,
                PriceData = new SessionLineItemPriceDataOptions
                {
                    Currency = valuta,
                    UnitAmount = (long)(s.JedinicnaCena * 100),
                    ProductData = new SessionLineItemPriceDataProductDataOptions
                    {
                        Name = stavkeKorpe.First(sk => sk.ProizvodId == s.ProizvodId).Proizvod!.Naziv
                    }
                }
            }).ToList(),
            Metadata = new Dictionary<string, string> { ["porudzbinaId"] = porudzbina.Id.ToString() }
        };

        var session = await new SessionService().CreateAsync(options);
        porudzbina.StripeSessionId = session.Id;
        await _db.SaveChangesAsync();

        return Ok(new { url = session.Url, porudzbinaId = porudzbina.Id });
    }

    /// <summary>
    /// Potvrda uplate sa stranice „uspeh" – pita Stripe da li je sesija plaćena i, ako jeste,
    /// označava porudžbinu kao PLACENU i beleži transakciju. Radi i bez pokrenutog webhook-a.
    /// </summary>
    [Authorize(Roles = "CUSTOMER")]
    [HttpPost("potvrdi/{sessionId}")]
    public async Task<ActionResult<object>> Potvrdi(string sessionId)
    {
        var secret = _config["Stripe:SecretKey"];
        if (string.IsNullOrWhiteSpace(secret))
            throw new BusinessException("Stripe nije konfigurisan.");

        StripeConfiguration.ApiKey = secret;
        Session session;
        try
        {
            session = await new SessionService().GetAsync(sessionId);
        }
        catch (StripeException)
        {
            throw new NotFoundException("Stripe sesija nije pronađena.");
        }

        if (session.PaymentStatus == "paid")
            await ObradiUspesnuUplatu(session);

        return Ok(new { placeno = session.PaymentStatus == "paid" });
    }

    /// <summary>
    /// Stripe webhook – detektuje uspešnu uplatu (checkout.session.completed),
    /// umanjuje stanje na lageru, označava porudžbinu kao PLACENU i beleži transakciju.
    /// </summary>
    [AllowAnonymous]
    [HttpPost("webhook")]
    public async Task<IActionResult> Webhook()
    {
        var json = await new StreamReader(Request.Body).ReadToEndAsync();
        var webhookSecret = _config["Stripe:WebhookSecret"];

        Event stripeEvent;
        try
        {
            stripeEvent = EventUtility.ConstructEvent(
                json, Request.Headers["Stripe-Signature"], webhookSecret,
                throwOnApiVersionMismatch: false);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Neuspela verifikacija Stripe webhook potpisa.");
            return BadRequest();
        }

        if (stripeEvent.Type == "checkout.session.completed" &&
            stripeEvent.Data.Object is Session session)
        {
            await ObradiUspesnuUplatu(session);
        }

        return Ok();
    }

    private async Task ObradiUspesnuUplatu(Session session)
    {
        if (session.Metadata == null ||
            !session.Metadata.TryGetValue("porudzbinaId", out var idStr) ||
            !int.TryParse(idStr, out var porudzbinaId))
            return;

        var porudzbina = await _db.Porudzbine
            .Include(p => p.Stavke).ThenInclude(s => s.Proizvod)
            .Include(p => p.Transakcija)
            .FirstOrDefaultAsync(p => p.Id == porudzbinaId);

        if (porudzbina == null || porudzbina.Status == StatusPorudzbine.PLACENA)
            return; // idempotentnost – obrađeno već ranije

        // Umanjenje stanja na lageru nakon uspešne uplate
        foreach (var s in porudzbina.Stavke)
        {
            if (s.Proizvod != null)
                s.Proizvod.KolicinaNaStanju = Math.Max(0, s.Proizvod.KolicinaNaStanju - s.Kolicina);
        }

        porudzbina.Status = StatusPorudzbine.PLACENA;

        porudzbina.Transakcija ??= new Transakcija { PorudzbinaId = porudzbina.Id };
        porudzbina.Transakcija.StripePaymentId = session.PaymentIntentId ?? session.Id;
        porudzbina.Transakcija.Iznos = porudzbina.UkupnaCena;
        porudzbina.Transakcija.Valuta = (session.Currency ?? "rsd").ToUpperInvariant();
        porudzbina.Transakcija.Status = StatusTransakcije.USPESNA;
        porudzbina.Transakcija.WebhookVerifikovan = true;
        porudzbina.Transakcija.DatumPlacanja = DateTime.UtcNow;

        // Pražnjenje korpe kupca
        var korpa = _db.Korpa.Where(k => k.KorisnikId == porudzbina.KorisnikId);
        _db.Korpa.RemoveRange(korpa);

        await _db.SaveChangesAsync();
        _logger.LogInformation("Porudžbina {Id} plaćena i evidentirana transakcija.", porudzbina.Id);
    }
}
