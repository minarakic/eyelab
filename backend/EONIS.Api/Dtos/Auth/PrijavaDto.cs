using System.ComponentModel.DataAnnotations;

namespace EONIS.Api.Dtos.Auth;

/// <summary>Podaci za prijavu (login) korisnika.</summary>
public class PrijavaDto
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Lozinka { get; set; } = string.Empty;
}
