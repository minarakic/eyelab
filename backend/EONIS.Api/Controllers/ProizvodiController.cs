using EONIS.Api.Data;
using EONIS.Api.Dtos.Common;
using EONIS.Api.Dtos.Proizvodi;
using EONIS.Api.Exceptions;
using EONIS.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EONIS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProizvodiController : ControllerBase
{
    private readonly EonisDbContext _db;
    public ProizvodiController(EonisDbContext db) => _db = db;

    /// <summary>
    /// Lista proizvoda sa pretragom, filtriranjem, sortiranjem i paginacijom (javno dostupno).
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<StranicniRezultat<ProizvodDto>>> Lista([FromQuery] ProizvodFilterDto filter)
    {
        var strana = filter.Strana < 1 ? 1 : filter.Strana;
        var velicina = filter.VelicinaStrane is < 1 or > 100 ? 10 : filter.VelicinaStrane;

        var upit = _db.Proizvodi.Include(p => p.Kategorija).AsQueryable();

        // Pretraga (neosetljiva na dijakritike: č/ć→c, đ→dj, ž→z, š→s)
        if (!string.IsNullOrWhiteSpace(filter.Pojam))
        {
            var q = NormalizujPojam(filter.Pojam);
            upit = upit.Where(p =>
                p.Naziv.ToLower()
                    .Replace("č", "c").Replace("ć", "c").Replace("đ", "dj").Replace("ž", "z").Replace("š", "s")
                    .Contains(q)
                || (p.Opis != null && p.Opis.ToLower()
                    .Replace("č", "c").Replace("ć", "c").Replace("đ", "dj").Replace("ž", "z").Replace("š", "s")
                    .Contains(q)));
        }

        // Filtriranje
        if (filter.KategorijaId is int kat)
            upit = upit.Where(p => p.KategorijaId == kat);
        if (filter.MinCena is decimal min)
            upit = upit.Where(p => p.Cena >= min);
        if (filter.MaxCena is decimal max)
            upit = upit.Where(p => p.Cena <= max);
        if (filter.SamoDostupni == true)
            upit = upit.Where(p => p.Dostupan && p.KolicinaNaStanju > 0);
        if (!string.IsNullOrWhiteSpace(filter.Brend))
            upit = upit.Where(p => p.Brend == filter.Brend);
        if (!string.IsNullOrWhiteSpace(filter.OblikOkvira))
            upit = upit.Where(p => p.OblikOkvira == filter.OblikOkvira);
        if (!string.IsNullOrWhiteSpace(filter.Boja))
            upit = upit.Where(p => p.Boja == filter.Boja);
        if (!string.IsNullOrWhiteSpace(filter.VrstaStakla))
            upit = upit.Where(p => p.VrstaStakla == filter.VrstaStakla);

        // Sortiranje
        upit = (filter.SortBy?.ToLowerInvariant()) switch
        {
            "cena" => filter.SortOpadajuce ? upit.OrderByDescending(p => p.Cena) : upit.OrderBy(p => p.Cena),
            "datum" => filter.SortOpadajuce ? upit.OrderByDescending(p => p.DatumKreiranja) : upit.OrderBy(p => p.DatumKreiranja),
            _ => filter.SortOpadajuce ? upit.OrderByDescending(p => p.Naziv) : upit.OrderBy(p => p.Naziv)
        };

        var ukupno = await upit.CountAsync();
        var stavke = await upit
            .Skip((strana - 1) * velicina)
            .Take(velicina)
            .Select(p => new ProizvodDto
            {
                Id = p.Id,
                Naziv = p.Naziv,
                Opis = p.Opis,
                Cena = p.Cena,
                KolicinaNaStanju = p.KolicinaNaStanju,
                Dostupan = p.Dostupan,
                UrlSlike = (p.UrlSlike != null && p.UrlSlike != "")
                    ? p.UrlSlike
                    : p.Slike.OrderBy(s => s.Redosled).Select(s => s.Url).FirstOrDefault(),
                DatumKreiranja = p.DatumKreiranja,
                KategorijaId = p.KategorijaId,
                KategorijaNaziv = p.Kategorija != null ? p.Kategorija.Naziv : null,
                Brend = p.Brend,
                OblikOkvira = p.OblikOkvira,
                Boja = p.Boja,
                VrstaStakla = p.VrstaStakla
            })
            .ToListAsync();

        return Ok(new StranicniRezultat<ProizvodDto>
        {
            Stavke = stavke,
            UkupnoStavki = ukupno,
            Strana = strana,
            VelicinaStrane = velicina
        });
    }

    /// <summary>Dostupne vrednosti za filtere (brend, oblik okvira, boja, vrsta stakla).</summary>
    [HttpGet("filteri")]
    public async Task<ActionResult<object>> Filteri()
    {
        return Ok(new
        {
            brendovi = await DistinctVrednosti(p => p.Brend),
            obliciOkvira = await DistinctVrednosti(p => p.OblikOkvira),
            boje = await DistinctVrednosti(p => p.Boja),
            vrsteStakla = await DistinctVrednosti(p => p.VrstaStakla)
        });
    }

    /// <summary>Jedan proizvod po Id-u (sa slikama).</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProizvodDto>> Jedan(int id)
    {
        var p = await _db.Proizvodi
            .Include(x => x.Kategorija)
            .Include(x => x.Slike)
            .FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new NotFoundException($"Proizvod sa Id={id} nije pronađen.");
        return Ok(MapToDto(p));
    }

    /// <summary>Kreiranje proizvoda (samo ADMIN).</summary>
    [Authorize(Roles = "ADMIN")]
    [HttpPost]
    public async Task<ActionResult<ProizvodDto>> Kreiraj(SacuvajProizvodDto dto)
    {
        await ProveriKategoriju(dto.KategorijaId);

        var p = new Proizvod
        {
            Naziv = dto.Naziv.Trim(),
            Opis = dto.Opis.Trim(),
            Cena = dto.Cena,
            KolicinaNaStanju = dto.KolicinaNaStanju,
            Dostupan = dto.Dostupan,
            UrlSlike = dto.UrlSlike,
            KategorijaId = dto.KategorijaId,
            Brend = dto.Brend,
            OblikOkvira = dto.OblikOkvira,
            Boja = dto.Boja,
            VrstaStakla = dto.VrstaStakla,
            Slike = NapraviSlike(dto.SlikeUrls)
        };
        _db.Proizvodi.Add(p);
        await _db.SaveChangesAsync();

        await _db.Entry(p).Reference(x => x.Kategorija).LoadAsync();
        return CreatedAtAction(nameof(Jedan), new { id = p.Id }, MapToDto(p));
    }

    /// <summary>Izmena proizvoda (samo ADMIN).</summary>
    [Authorize(Roles = "ADMIN")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Izmeni(int id, SacuvajProizvodDto dto)
    {
        var p = await _db.Proizvodi.Include(x => x.Slike).FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new NotFoundException($"Proizvod sa Id={id} nije pronađen.");

        await ProveriKategoriju(dto.KategorijaId);

        p.Naziv = dto.Naziv.Trim();
        p.Opis = dto.Opis.Trim();
        p.Cena = dto.Cena;
        p.KolicinaNaStanju = dto.KolicinaNaStanju;
        p.Dostupan = dto.Dostupan;
        p.UrlSlike = dto.UrlSlike;
        p.KategorijaId = dto.KategorijaId;
        p.Brend = dto.Brend;
        p.OblikOkvira = dto.OblikOkvira;
        p.Boja = dto.Boja;
        p.VrstaStakla = dto.VrstaStakla;

        // Sinhronizacija slika (obriši stare, dodaj nove po redosledu)
        _db.SlikeProizvoda.RemoveRange(p.Slike);
        p.Slike = NapraviSlike(dto.SlikeUrls);

        await _db.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Brisanje proizvoda (samo ADMIN). Nije moguće ako je u korpama ili porudžbinama.</summary>
    [Authorize(Roles = "ADMIN")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Obrisi(int id)
    {
        var p = await _db.Proizvodi.FindAsync(id)
            ?? throw new NotFoundException($"Proizvod sa Id={id} nije pronađen.");

        if (await _db.StavkePorudzbine.AnyAsync(s => s.ProizvodId == id) ||
            await _db.Korpa.AnyAsync(s => s.ProizvodId == id))
            throw new BusinessException(
                "Proizvod se ne može obrisati jer se koristi u korpama ili porudžbinama. Označite ga kao nedostupan.");

        _db.Proizvodi.Remove(p);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // --------- pomoćne metode ---------

    private async Task<List<string>> DistinctVrednosti(System.Linq.Expressions.Expression<Func<Proizvod, string?>> izbor)
    {
        return await _db.Proizvodi.Select(izbor)
            .Where(v => v != null && v != "")
            .Distinct()
            .OrderBy(v => v)
            .Select(v => v!)
            .ToListAsync();
    }

    /// <summary>Svodi pojam na ASCII oblik radi pretrage neosetljive na dijakritike.</summary>
    private static string NormalizujPojam(string s) =>
        s.Trim().ToLowerInvariant()
            .Replace("č", "c").Replace("ć", "c").Replace("đ", "dj").Replace("ž", "z").Replace("š", "s");

    private static List<SlikaProizvoda> NapraviSlike(List<string> urls)
    {
        return urls
            .Where(u => !string.IsNullOrWhiteSpace(u))
            .Select((u, i) => new SlikaProizvoda { Url = u.Trim(), Redosled = i })
            .ToList();
    }

    private async Task ProveriKategoriju(int kategorijaId)
    {
        if (!await _db.Kategorije.AnyAsync(k => k.Id == kategorijaId))
            throw new BusinessException($"Kategorija sa Id={kategorijaId} ne postoji.");
    }

    private static ProizvodDto MapToDto(Proizvod p) => new()
    {
        Id = p.Id,
        Naziv = p.Naziv,
        Opis = p.Opis,
        Cena = p.Cena,
        KolicinaNaStanju = p.KolicinaNaStanju,
        Dostupan = p.Dostupan,
        UrlSlike = p.UrlSlike,
        DatumKreiranja = p.DatumKreiranja,
        KategorijaId = p.KategorijaId,
        KategorijaNaziv = p.Kategorija?.Naziv,
        Brend = p.Brend,
        OblikOkvira = p.OblikOkvira,
        Boja = p.Boja,
        VrstaStakla = p.VrstaStakla,
        Slike = p.Slike.OrderBy(s => s.Redosled).Select(s => s.Url).ToList()
    };
}
