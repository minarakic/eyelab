using System.Security.Claims;
using EONIS.Api.Data;
using EONIS.Api.Dtos.Auth;
using EONIS.Api.Exceptions;
using EONIS.Api.Models;
using EONIS.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EONIS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly EonisDbContext _db;
    private readonly ITokenService _tokenService;

    public AuthController(EonisDbContext db, ITokenService tokenService)
    {
        _db = db;
        _tokenService = tokenService;
    }

    /// <summary>Registracija novog korisnika (uloga CUSTOMER).</summary>
    [HttpPost("registracija")]
    public async Task<ActionResult<AuthOdgovorDto>> Registracija(RegistracijaDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        if (await _db.Korisnici.AnyAsync(k => k.Email == email))
            throw new ConflictException("Korisnik sa datom email adresom već postoji.");

        var korisnik = new Korisnik
        {
            Ime = dto.Ime.Trim(),
            Prezime = dto.Prezime.Trim(),
            Email = email,
            LozinkaHash = BCrypt.Net.BCrypt.HashPassword(dto.Lozinka),
            Telefon = dto.Telefon,
            Adresa = dto.Adresa,
            Uloga = Uloga.CUSTOMER
        };

        _db.Korisnici.Add(korisnik);
        await _db.SaveChangesAsync();

        return Ok(KreirajOdgovor(korisnik));
    }

    /// <summary>Prijava (login) korisnika – vraća JWT token.</summary>
    [HttpPost("prijava")]
    public async Task<ActionResult<AuthOdgovorDto>> Prijava(PrijavaDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var korisnik = await _db.Korisnici.FirstOrDefaultAsync(k => k.Email == email);

        if (korisnik is null || !BCrypt.Net.BCrypt.Verify(dto.Lozinka, korisnik.LozinkaHash))
            throw new UnauthorizedAppException("Neispravan email ili lozinka.");

        if (!korisnik.Aktivan)
            throw new UnauthorizedAppException("Nalog je deaktiviran.");

        return Ok(KreirajOdgovor(korisnik));
    }

    /// <summary>Podaci o trenutno prijavljenom korisniku.</summary>
    [Authorize]
    [HttpGet("ja")]
    public async Task<ActionResult<object>> Ja()
    {
        var id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var korisnik = await _db.Korisnici.FindAsync(id)
            ?? throw new NotFoundException("Korisnik nije pronađen.");

        return Ok(new
        {
            korisnik.Id,
            korisnik.Ime,
            korisnik.Prezime,
            korisnik.Email,
            korisnik.Telefon,
            korisnik.Adresa,
            Uloga = korisnik.Uloga.ToString()
        });
    }

    private AuthOdgovorDto KreirajOdgovor(Korisnik korisnik)
    {
        var (token, istek) = _tokenService.KreirajToken(korisnik);
        return new AuthOdgovorDto
        {
            KorisnikId = korisnik.Id,
            Token = token,
            IstekTokena = istek,
            Email = korisnik.Email,
            Ime = korisnik.Ime,
            Prezime = korisnik.Prezime,
            Uloga = korisnik.Uloga.ToString()
        };
    }
}
