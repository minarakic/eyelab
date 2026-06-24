using System.ComponentModel.DataAnnotations;

namespace EONIS.Api.Dtos.Obavestenja;

//Zahtev za obaveštenje
public class KreirajObavestenjeDto
{
    [Required]
    public int ProizvodId { get; set; }
}

//Prikaz zahteva za obaveštenje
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
