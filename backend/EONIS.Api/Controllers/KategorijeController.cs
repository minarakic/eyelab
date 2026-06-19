using EONIS.Api.Data;
using EONIS.Api.Dtos.Kategorije;
using EONIS.Api.Exceptions;
using EONIS.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EONIS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class KategorijeController : ControllerBase
{
    private readonly EonisDbContext _db;
    public KategorijeController(EonisDbContext db) => _db = db;

    /// <summary>Sve kategorije (javno dostupno).</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<KategorijaDto>>> Sve()
    {
        var kategorije = await _db.Kategorije
            .Select(k => new KategorijaDto
            {
                Id = k.Id,
                Naziv = k.Naziv,
                Opis = k.Opis,
                UrlSlike = k.UrlSlike,
                BrojProizvoda = k.Proizvodi.Count
            })
            .ToListAsync();
        return Ok(kategorije);
    }

    /// <summary>Jedna kategorija po Id-u.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<KategorijaDto>> Jedna(int id)
    {
        var k = await _db.Kategorije.Include(x => x.Proizvodi).FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new NotFoundException($"Kategorija sa Id={id} nije pronađena.");

        return Ok(new KategorijaDto
        {
            Id = k.Id,
            Naziv = k.Naziv,
            Opis = k.Opis,
            UrlSlike = k.UrlSlike,
            BrojProizvoda = k.Proizvodi.Count
        });
    }

    /// <summary>Kreiranje kategorije (samo ADMIN).</summary>
    [Authorize(Roles = "ADMIN")]
    [HttpPost]
    public async Task<ActionResult<KategorijaDto>> Kreiraj(SacuvajKategorijuDto dto)
    {
        var naziv = dto.Naziv.Trim();
        if (await _db.Kategorije.AnyAsync(k => k.Naziv == naziv))
            throw new ConflictException("Kategorija sa datim nazivom već postoji.");

        var k = new Kategorija { Naziv = naziv, Opis = dto.Opis, UrlSlike = dto.UrlSlike };
        _db.Kategorije.Add(k);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(Jedna), new { id = k.Id }, new KategorijaDto
        {
            Id = k.Id, Naziv = k.Naziv, Opis = k.Opis, UrlSlike = k.UrlSlike
        });
    }

    /// <summary>Izmena kategorije (samo ADMIN).</summary>
    [Authorize(Roles = "ADMIN")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Izmeni(int id, SacuvajKategorijuDto dto)
    {
        var k = await _db.Kategorije.FindAsync(id)
            ?? throw new NotFoundException($"Kategorija sa Id={id} nije pronađena.");

        var naziv = dto.Naziv.Trim();
        if (await _db.Kategorije.AnyAsync(x => x.Naziv == naziv && x.Id != id))
            throw new ConflictException("Druga kategorija sa datim nazivom već postoji.");

        k.Naziv = naziv;
        k.Opis = dto.Opis;
        k.UrlSlike = dto.UrlSlike;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Brisanje kategorije (samo ADMIN). Nije moguće ako sadrži proizvode.</summary>
    [Authorize(Roles = "ADMIN")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Obrisi(int id)
    {
        var k = await _db.Kategorije.Include(x => x.Proizvodi).FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new NotFoundException($"Kategorija sa Id={id} nije pronađena.");

        if (k.Proizvodi.Any())
            throw new BusinessException("Kategorija se ne može obrisati jer sadrži proizvode.");

        _db.Kategorije.Remove(k);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
