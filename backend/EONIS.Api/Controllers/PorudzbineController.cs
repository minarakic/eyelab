using System.Security.Claims;
using EONIS.Api.Data;
using EONIS.Api.Dtos.Porudzbine;
using EONIS.Api.Exceptions;
using EONIS.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EONIS.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PorudzbineController : ControllerBase
{
    private readonly EonisDbContext _db;
    public PorudzbineController(EonisDbContext db) => _db = db;

    private int KorisnikId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private bool JeAdmin => User.IsInRole("ADMIN");

    // Kreiranje porudžbine iz korpe (checkout)
    [Authorize(Roles = "CUSTOMER")]
    [HttpPost]
    public async Task<ActionResult<PorudzbinaDto>> Kreiraj(KreirajPorudzbinuDto dto)
    {
        var stavkeKorpe = await _db.Korpa
            .Include(s => s.Proizvod)
            .Where(s => s.KorisnikId == KorisnikId)
            .ToListAsync();

        if (stavkeKorpe.Count == 0)
            throw new BusinessException("Korpa je prazna – nije moguće kreirati porudžbinu.");

        //Ponovna provera dostupnosti i stanja
        foreach (var sk in stavkeKorpe)
        {
            if (!sk.Proizvod!.Dostupan)
                throw new BusinessException($"Proizvod '{sk.Proizvod.Naziv}' trenutno nije dostupan.");
            if (sk.Kolicina > sk.Proizvod.KolicinaNaStanju)
                throw new BusinessException(
                    $"Nedovoljna količina za '{sk.Proizvod.Naziv}'. Dostupno: {sk.Proizvod.KolicinaNaStanju}, traženo: {sk.Kolicina}.");
        }

        var porudzbina = new Porudzbina
        {
            KorisnikId = KorisnikId,
            AdresaDostave = dto.AdresaDostave.Trim(),
            Status = StatusPorudzbine.KREIRANA,
            Stavke = stavkeKorpe.Select(sk => new StavkaPorudzbine
            {
                ProizvodId = sk.ProizvodId,
                Kolicina = sk.Kolicina,
                JedinicnaCena = sk.Proizvod!.Cena   // zamrznuta cena
            }).ToList()
        };
        porudzbina.UkupnaCena = porudzbina.Stavke.Sum(s => s.JedinicnaCena * s.Kolicina);

        //  Smanjenje stanja na lageru
        foreach (var sk in stavkeKorpe)
            sk.Proizvod!.KolicinaNaStanju -= sk.Kolicina;

        //  Pražnjenje korpe
        _db.Korpa.RemoveRange(stavkeKorpe);
        _db.Porudzbine.Add(porudzbina);

        await _db.SaveChangesAsync();

        var rezultat = await UcitajDto(porudzbina.Id);
        return CreatedAtAction(nameof(Jedna), new { id = porudzbina.Id }, rezultat);
    }

    //Porudžbine trenutno prijavljenog korisnika
    [Authorize(Roles = "CUSTOMER")]
    [HttpGet("moje")]
    public async Task<ActionResult<IEnumerable<PorudzbinaDto>>> Moje()
    {
        var porudzbine = await Upit()
            .Where(p => p.KorisnikId == KorisnikId)
            .OrderByDescending(p => p.DatumKreiranja)
            .ToListAsync();
        return Ok(porudzbine);
    }

    //Sve porudžbine
    [Authorize(Roles = "ADMIN")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PorudzbinaDto>>> Sve([FromQuery] StatusPorudzbine? status)
    {
        var upit = Upit();
        if (status is StatusPorudzbine s)
            upit = upit.Where(p => p.Status == s);

        var porudzbine = await upit.OrderByDescending(p => p.DatumKreiranja).ToListAsync();
        return Ok(porudzbine);
    }

    //Jedna porudžbina
    [HttpGet("{id:int}")]
    public async Task<ActionResult<PorudzbinaDto>> Jedna(int id)
    {
        var p = await UcitajDto(id);
        if (!JeAdmin && p.KorisnikId != KorisnikId)
            throw new NotFoundException($"Porudžbina sa Id={id} nije pronađena.");
        return Ok(p);
    }

    // Izmena statusa porudžbine 
    [Authorize(Roles = "ADMIN")]
    [HttpPut("{id:int}/status")]
    public async Task<ActionResult<PorudzbinaDto>> IzmeniStatus(int id, IzmeniStatusDto dto)
    {
        var p = await _db.Porudzbine
            .Include(x => x.Stavke).ThenInclude(s => s.Proizvod)
            .Include(x => x.Transakcija)
            .FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new NotFoundException($"Porudžbina sa Id={id} nije pronađena.");

        var prethodniStatus = p.Status;
        p.Status = dto.Status;

        if (dto.Status == StatusPorudzbine.PLACENA && prethodniStatus != StatusPorudzbine.PLACENA)
        {
            if (prethodniStatus == StatusPorudzbine.KREIRANA)
            {
                foreach (var stavka in p.Stavke)
                {
                    if (stavka.Proizvod != null)
                        stavka.Proizvod.KolicinaNaStanju = Math.Max(0, stavka.Proizvod.KolicinaNaStanju - stavka.Kolicina);
                }

                var korpa = _db.Korpa.Where(k => k.KorisnikId == p.KorisnikId);
                _db.Korpa.RemoveRange(korpa);
            }

            if (p.Transakcija == null)
            {
                p.Transakcija = new Transakcija
                {
                    PorudzbinaId = p.Id,
                    Iznos = p.UkupnaCena,
                    Valuta = "RSD",
                    Status = StatusTransakcije.USPESNA,
                    StripePaymentId = $"MANUAL_{p.Id}",
                    WebhookVerifikovan = false,
                    DatumPlacanja = DateTime.UtcNow
                };
            }
        }

        await _db.SaveChangesAsync();
        return Ok(await UcitajDto(id));
    }


    private IQueryable<PorudzbinaDto> Upit() =>
        _db.Porudzbine
            .Include(p => p.Korisnik)
            .Include(p => p.Stavke).ThenInclude(s => s.Proizvod)
            .Select(p => new PorudzbinaDto
            {
                Id = p.Id,
                DatumKreiranja = p.DatumKreiranja,
                Status = p.Status,
                UkupnaCena = p.UkupnaCena,
                AdresaDostave = p.AdresaDostave,
                KorisnikId = p.KorisnikId,
                KorisnikEmail = p.Korisnik!.Email,
                Stavke = p.Stavke.Select(s => new StavkaPorudzbineDto
                {
                    ProizvodId = s.ProizvodId,
                    NazivProizvoda = s.Proizvod!.Naziv,
                    Kolicina = s.Kolicina,
                    JedinicnaCena = s.JedinicnaCena
                })
            });

    private async Task<PorudzbinaDto> UcitajDto(int id) =>
        await Upit().FirstOrDefaultAsync(p => p.Id == id)
            ?? throw new NotFoundException($"Porudžbina sa Id={id} nije pronađena.");
}
