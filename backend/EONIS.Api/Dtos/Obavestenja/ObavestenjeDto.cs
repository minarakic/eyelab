using System.ComponentModel.DataAnnotations;

namespace EONIS.Api.Dtos.Obavestenja;

/// <summary>Zahtev za obaveštenje (kupac šalje samo proizvod).</summary>
public class KreirajObavestenjeDto
{
    [Required]
    public int ProizvodId { get; set; }
}

/// <summary>Prikaz zahteva za obaveštenje (admin).</summary>
public class ObavestenjeDto
{
    public int Id { get; set; }
    public int ProizvodId { get; set; }
    public string NazivProizvoda { get; set; } = string.Empty;
    public int KolicinaNaStanju { get; set; }
    public bool ProizvodDostupan { get; set; }
    public string KupacImePrezime { get; set; } = string.Empty;
    public string KorisnikEmail { get; set; } = string.Empty;
    public DateTime DatumZahteva { get; set; }
    public bool Obradjeno { get; set; }
}
