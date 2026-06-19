using EONIS.Api.Data;
using EONIS.Api.Dtos.Transakcije;
using EONIS.Api.Exceptions;
using EONIS.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EONIS.Api.Controllers;

[Authorize(Roles = "ADMIN")]
[ApiController]
[Route("api/[controller]")]
public class TransakcijeController : ControllerBase
{
    private readonly EonisDbContext _db;
    public TransakcijeController(EonisDbContext db) => _db = db;

    /// <summary>Sve transakcije (samo ADMIN), uz opcioni filter po statusu.</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TransakcijaDto>>> Sve([FromQuery] StatusTransakcije? status)
    {
        var upit = Upit();
        if (status is StatusTransakcije s)
            upit = upit.Where(t => t.Status == s);

        return Ok(await upit.OrderByDescending(t => t.DatumPlacanja).ToListAsync());
    }

    /// <summary>Jedna transakcija po Id-u.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TransakcijaDto>> Jedna(int id) =>
        Ok(await UcitajDto(id));

    /// <summary>Transakcija za datu porudžbinu.</summary>
    [HttpGet("porudzbina/{porudzbinaId:int}")]
    public async Task<ActionResult<TransakcijaDto>> ZaPorudzbinu(int porudzbinaId)
    {
        var t = await Upit().FirstOrDefaultAsync(x => x.PorudzbinaId == porudzbinaId)
            ?? throw new NotFoundException($"Transakcija za porudžbinu Id={porudzbinaId} nije pronađena.");
        return Ok(t);
    }

    /// <summary>Kreiranje transakcije (u praksi je kreira Stripe webhook – Zadatak IV).</summary>
    [HttpPost]
    public async Task<ActionResult<TransakcijaDto>> Kreiraj(KreirajTransakcijuDto dto)
    {
        if (!await _db.Porudzbine.AnyAsync(p => p.Id == dto.PorudzbinaId))
            throw new NotFoundException($"Porudžbina sa Id={dto.PorudzbinaId} nije pronađena.");

        if (await _db.Transakcije.AnyAsync(t => t.PorudzbinaId == dto.PorudzbinaId))
            throw new ConflictException("Za datu porudžbinu već postoji transakcija.");

        var t = new Transakcija
        {
            PorudzbinaId = dto.PorudzbinaId,
            Iznos = dto.Iznos,
            Valuta = dto.Valuta,
            Status = dto.Status,
            StripePaymentId = dto.StripePaymentId,
            WebhookVerifikovan = dto.WebhookVerifikovan
        };
        _db.Transakcije.Add(t);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(Jedna), new { id = t.Id }, await UcitajDto(t.Id));
    }

    /// <summary>Izmena statusa transakcije.</summary>
    [HttpPut("{id:int}/status")]
    public async Task<ActionResult<TransakcijaDto>> IzmeniStatus(int id, IzmeniStatusTransakcijeDto dto)
    {
        var t = await _db.Transakcije.FindAsync(id)
            ?? throw new NotFoundException($"Transakcija sa Id={id} nije pronađena.");

        t.Status = dto.Status;
        await _db.SaveChangesAsync();
        return Ok(await UcitajDto(id));
    }

    /// <summary>Brisanje transakcije.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Obrisi(int id)
    {
        var t = await _db.Transakcije.FindAsync(id)
            ?? throw new NotFoundException($"Transakcija sa Id={id} nije pronađena.");

        _db.Transakcije.Remove(t);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // --------- pomoćne metode ---------

    private IQueryable<TransakcijaDto> Upit() =>
        _db.Transakcije
            .Include(t => t.Porudzbina!).ThenInclude(p => p.Korisnik)
            .Include(t => t.Porudzbina!).ThenInclude(p => p.Stavke).ThenInclude(s => s.Proizvod)
            .Select(t => new TransakcijaDto
            {
                Id = t.Id,
                PorudzbinaId = t.PorudzbinaId,
                Iznos = t.Iznos,
                Valuta = t.Valuta,
                Status = t.Status,
                StripePaymentId = t.StripePaymentId,
                WebhookVerifikovan = t.WebhookVerifikovan,
                DatumPlacanja = t.DatumPlacanja,
                KorisnikId = t.Porudzbina!.KorisnikId,
                KorisnikEmail = t.Porudzbina.Korisnik!.Email,
                KupacImePrezime = t.Porudzbina.Korisnik.Ime + " " + t.Porudzbina.Korisnik.Prezime,
                Stavke = t.Porudzbina.Stavke.Select(s => new TransakcijaStavkaDto
                {
                    ProizvodId = s.ProizvodId,
                    NazivProizvoda = s.Proizvod!.Naziv,
                    Kolicina = s.Kolicina,
                    JedinicnaCena = s.JedinicnaCena
                })
            });

    private async Task<TransakcijaDto> UcitajDto(int id) =>
        await Upit().FirstOrDefaultAsync(t => t.Id == id)
            ?? throw new NotFoundException($"Transakcija sa Id={id} nije pronađena.");
}
