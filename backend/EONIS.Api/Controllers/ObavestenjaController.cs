using System.Security.Claims;
using EONIS.Api.Data;
using EONIS.Api.Dtos.Obavestenja;
using EONIS.Api.Exceptions;
using EONIS.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EONIS.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ObavestenjaController : ControllerBase
{
    private readonly EonisDbContext _db;
    public ObavestenjaController(EonisDbContext db) => _db = db;

    private int KorisnikId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>Kupac traži obaveštenje kada proizvod ponovo bude dostupan.</summary>
    [HttpPost]
    public async Task<IActionResult> Kreiraj(KreirajObavestenjeDto dto)
    {
        if (!await _db.Proizvodi.AnyAsync(p => p.Id == dto.ProizvodId))
            throw new NotFoundException($"Proizvod sa Id={dto.ProizvodId} nije pronađen.");

        var vecPostoji = await _db.Obavestenja.AnyAsync(o =>
            o.KorisnikId == KorisnikId && o.ProizvodId == dto.ProizvodId && !o.Obradjeno);

        if (!vecPostoji)
        {
            _db.Obavestenja.Add(new Obavestenje { KorisnikId = KorisnikId, ProizvodId = dto.ProizvodId });
            await _db.SaveChangesAsync();
        }

        return Ok(new { poruka = "Obavestićemo vas kada proizvod bude dostupan." });
    }

    /// <summary>Sve zahteve za obaveštenja vidi administrator.</summary>
    [Authorize(Roles = "ADMIN")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ObavestenjeDto>>> Sve([FromQuery] bool? samoNeobradjena)
    {
        var upit = _db.Obavestenja
            .Include(o => o.Korisnik)
            .Include(o => o.Proizvod)
            .AsQueryable();

        if (samoNeobradjena == true)
            upit = upit.Where(o => !o.Obradjeno);

        var lista = await upit
            .OrderByDescending(o => o.DatumZahteva)
            .Select(o => new ObavestenjeDto
            {
                Id = o.Id,
                ProizvodId = o.ProizvodId,
                NazivProizvoda = o.Proizvod!.Naziv,
                KolicinaNaStanju = o.Proizvod.KolicinaNaStanju,
                ProizvodDostupan = o.Proizvod.Dostupan && o.Proizvod.KolicinaNaStanju > 0,
                KupacImePrezime = o.Korisnik!.Ime + " " + o.Korisnik.Prezime,
                KorisnikEmail = o.Korisnik.Email,
                DatumZahteva = o.DatumZahteva,
                Obradjeno = o.Obradjeno
            })
            .ToListAsync();

        return Ok(lista);
    }

    /// <summary>Označavanje zahteva kao obrađenog (admin).</summary>
    [Authorize(Roles = "ADMIN")]
    [HttpPut("{id:int}/obradjeno")]
    public async Task<IActionResult> Obradjeno(int id)
    {
        var o = await _db.Obavestenja.FindAsync(id)
            ?? throw new NotFoundException($"Zahtev sa Id={id} nije pronađen.");
        o.Obradjeno = true;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Brisanje zahteva (admin).</summary>
    [Authorize(Roles = "ADMIN")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Obrisi(int id)
    {
        var o = await _db.Obavestenja.FindAsync(id)
            ?? throw new NotFoundException($"Zahtev sa Id={id} nije pronađen.");
        _db.Obavestenja.Remove(o);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
