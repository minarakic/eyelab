using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EONIS.Api.Models;
using Microsoft.IdentityModel.Tokens;

namespace EONIS.Api.Services;

public interface ITokenService
{
    (string token, DateTime istek) KreirajToken(Korisnik korisnik);
}

/// <summary>Generiše JWT token sa claim-ovima korisnika (uključujući ulogu za RBAC).</summary>
public class TokenService : ITokenService
{
    private readonly IConfiguration _config;

    public TokenService(IConfiguration config) => _config = config;

    public (string token, DateTime istek) KreirajToken(Korisnik korisnik)
    {
        var jwt = _config.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var istek = DateTime.UtcNow.AddMinutes(int.Parse(jwt["ExpireMinutes"] ?? "120"));

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, korisnik.Id.ToString()),
            new(ClaimTypes.NameIdentifier, korisnik.Id.ToString()),
            new(ClaimTypes.Email, korisnik.Email),
            new(ClaimTypes.Role, korisnik.Uloga.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: jwt["Issuer"],
            audience: jwt["Audience"],
            claims: claims,
            expires: istek,
            signingCredentials: credentials);

        return (new JwtSecurityTokenHandler().WriteToken(token), istek);
    }
}
