using System.Security.Claims;
using EONIS.Api.Data;
using EONIS.Api.Dtos.Korpa;
using EONIS.Api.Exceptions;
using EONIS.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EONIS.Api.Controllers;

[Authorize(Roles = "CUSTOMER")]
[ApiController]
[Route("api/[controller]")]
public class KorpaController : ControllerBase
{
    private readonly EonisDbContext _db;
    public KorpaController(EonisDbContext db) => _db = db;

    private int KorisnikId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>Sadržaj korpe trenutno prijavljenog korisnika.</summary>
    [HttpGet]
    public async Task<ActionResult<KorpaDto>> Moja()
    {
        var stavke = await _db.Korpa
            .Include(s => s.Proizvod)
            .Where(s => s.KorisnikId == KorisnikId)
            .OrderBy(s => s.DatumDodavanja)
            .Select(s => new StavkaKorpeDto
            {
                Id = s.Id,
                ProizvodId = s.ProizvodId,
                NazivProizvoda = s.Proizvod!.Naziv,
                Cena = s.Proizvod.Cena,
                Kolicina = s.Kolicina,
                UrlSlike = s.Proizvod.UrlSlike,
                KolicinaNaStanju = s.Proizvod.KolicinaNaStanju
            })
            .ToListAsync();

        return Ok(new KorpaDto
        {
            Stavke = stavke,
            UkupnoStavki = stavke.Sum(s => s.Kolicina),
            UkupnaCena = stavke.Sum(s => s.UkupnaCenaStavke)
        });
    }

    /// <summary>
    /// Dodavanje proizvoda u korpu. Biznis pravilo: ukupna tražena količina ne sme
    /// premašiti raspoloživo stanje na lageru.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<KorpaDto>> Dodaj(DodajUKorpuDto dto)
    {
        var proizvod = await _db.Proizvodi.FindAsync(dto.ProizvodId)
            ?? throw new NotFoundException($"Proizvod sa Id={dto.ProizvodId} nije pronađen.");

        if (!proizvod.Dostupan)
            throw new BusinessException("Proizvod trenutno nije dostupan.");

        var postojeca = await _db.Korpa
            .FirstOrDefaultAsync(s => s.KorisnikId == KorisnikId && s.ProizvodId == dto.ProizvodId);

        var ukupnaTrazena = (postojeca?.Kolicina ?? 0) + dto.Kolicina;
        if (ukupnaTrazena > proizvod.KolicinaNaStanju)
            throw new BusinessException(
                $"Nedovoljna količina na stanju. Dostupno: {proizvod.KolicinaNaStanju}, " +
                $"a u korpi bi bilo: {ukupnaTrazena}.");

        if (postojeca is null)
        {
            _db.Korpa.Add(new Korpa
            {
                KorisnikId = KorisnikId,
                ProizvodId = dto.ProizvodId,
                Kolicina = dto.Kolicina
            });
        }
        else
        {
            postojeca.Kolicina = ukupnaTrazena;
        }

        await _db.SaveChangesAsync();
        return await Moja();
    }

    /// <summary>Izmena količine stavke u korpi (uz proveru stanja).</summary>
    [HttpPut("{id:int}")]
    public async Task<ActionResult<KorpaDto>> Izmeni(int id, IzmeniKolicinuDto dto)
    {
        var stavka = await _db.Korpa.Include(s => s.Proizvod)
            .FirstOrDefaultAsync(s => s.Id == id && s.KorisnikId == KorisnikId)
            ?? throw new NotFoundException("Stavka korpe nije pronađena.");

        if (dto.Kolicina > stavka.Proizvod!.KolicinaNaStanju)
            throw new BusinessException(
                $"Nedovoljna količina na stanju. Dostupno: {stavka.Proizvod.KolicinaNaStanju}.");

        stavka.Kolicina = dto.Kolicina;
        await _db.SaveChangesAsync();
        return await Moja();
    }

    /// <summary>Uklanjanje jedne stavke iz korpe.</summary>
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<KorpaDto>> Ukloni(int id)
    {
        var stavka = await _db.Korpa
            .FirstOrDefaultAsync(s => s.Id == id && s.KorisnikId == KorisnikId)
            ?? throw new NotFoundException("Stavka korpe nije pronađena.");

        _db.Korpa.Remove(stavka);
        await _db.SaveChangesAsync();
        return await Moja();
    }

    /// <summary>Pražnjenje cele korpe.</summary>
    [HttpDelete]
    public async Task<IActionResult> Isprazni()
    {
        var stavke = _db.Korpa.Where(s => s.KorisnikId == KorisnikId);
        _db.Korpa.RemoveRange(stavke);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
