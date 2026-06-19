using System.Security.Claims;
using EONIS.Api.Data;
using EONIS.Api.Dtos.Common;
using EONIS.Api.Dtos.Korisnici;
using EONIS.Api.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EONIS.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class KorisniciController : ControllerBase
{
    private readonly EonisDbContext _db;
    public KorisniciController(EonisDbContext db) => _db = db;

    private int KorisnikId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>Lista korisnika sa pretragom i paginacijom (samo ADMIN).</summary>
    [Authorize(Roles = "ADMIN")]
    [HttpGet]
    public async Task<ActionResult<StranicniRezultat<KorisnikDto>>> Lista(
        [FromQuery] string? pojam, [FromQuery] int strana = 1, [FromQuery] int velicinaStrane = 10)
    {
        strana = strana < 1 ? 1 : strana;
        velicinaStrane = velicinaStrane is < 1 or > 100 ? 10 : velicinaStrane;

        var upit = _db.Korisnici.AsQueryable();
        if (!string.IsNullOrWhiteSpace(pojam))
        {
            var p = pojam.Trim();
            upit = upit.Where(k => k.Email.Contains(p) || k.Ime.Contains(p) || k.Prezime.Contains(p));
        }

        var ukupno = await upit.CountAsync();
        var stavke = await upit
            .OrderBy(k => k.Prezime).ThenBy(k => k.Ime)
            .Skip((strana - 1) * velicinaStrane).Take(velicinaStrane)
            .Select(k => new KorisnikDto
            {
                Id = k.Id,
                Ime = k.Ime,
                Prezime = k.Prezime,
                Email = k.Email,
                Telefon = k.Telefon,
                Adresa = k.Adresa,
                Uloga = k.Uloga,
                Aktivan = k.Aktivan,
                DatumRegistracije = k.DatumRegistracije
            })
            .ToListAsync();

        return Ok(new StranicniRezultat<KorisnikDto>
        {
            Stavke = stavke, UkupnoStavki = ukupno, Strana = strana, VelicinaStrane = velicinaStrane
        });
    }

    /// <summary>Jedan korisnik (samo ADMIN).</summary>
    [Authorize(Roles = "ADMIN")]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<KorisnikDto>> Jedan(int id)
    {
        var k = await _db.Korisnici.FindAsync(id)
            ?? throw new NotFoundException($"Korisnik sa Id={id} nije pronađen.");
        return Ok(MapDto(k));
    }

    /// <summary>Izmena korisnika – uloga i status (samo ADMIN).</summary>
    [Authorize(Roles = "ADMIN")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<KorisnikDto>> Izmeni(int id, IzmeniKorisnikaDto dto)
    {
        var k = await _db.Korisnici.FindAsync(id)
            ?? throw new NotFoundException($"Korisnik sa Id={id} nije pronađen.");

        k.Ime = dto.Ime.Trim();
        k.Prezime = dto.Prezime.Trim();
        k.Telefon = dto.Telefon;
        k.Adresa = dto.Adresa;
        k.Uloga = dto.Uloga;
        k.Aktivan = dto.Aktivan;
        await _db.SaveChangesAsync();
        return Ok(MapDto(k));
    }

    /// <summary>Brisanje korisnika (samo ADMIN). Nije moguće ako ima porudžbine.</summary>
    [Authorize(Roles = "ADMIN")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Obrisi(int id)
    {
        var k = await _db.Korisnici.FindAsync(id)
            ?? throw new NotFoundException($"Korisnik sa Id={id} nije pronađen.");

        if (id == KorisnikId)
            throw new BusinessException("Ne možete obrisati sopstveni nalog.");

        if (await _db.Porudzbine.AnyAsync(p => p.KorisnikId == id))
            throw new BusinessException("Korisnik se ne može obrisati jer ima porudžbine. Deaktivirajte nalog.");

        _db.Korisnici.Remove(k);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Izmena sopstvenog profila (svaki prijavljeni korisnik).</summary>
    [HttpPut("profil")]
    public async Task<ActionResult<KorisnikDto>> IzmeniProfil(IzmeniProfilDto dto)
    {
        var k = await _db.Korisnici.FindAsync(KorisnikId)
            ?? throw new NotFoundException("Korisnik nije pronađen.");

        k.Ime = dto.Ime.Trim();
        k.Prezime = dto.Prezime.Trim();
        k.Telefon = dto.Telefon;
        k.Adresa = dto.Adresa;
        await _db.SaveChangesAsync();
        return Ok(MapDto(k));
    }

    private static KorisnikDto MapDto(Models.Korisnik k) => new()
    {
        Id = k.Id,
        Ime = k.Ime,
        Prezime = k.Prezime,
        Email = k.Email,
        Telefon = k.Telefon,
        Adresa = k.Adresa,
        Uloga = k.Uloga,
        Aktivan = k.Aktivan,
        DatumRegistracije = k.DatumRegistracije
    };
}
