namespace EONIS.Api.Models;

//Jedna slika iz galerije proizvoda, više slika u kliznoj galeriji
public class SlikaProizvoda
{
    public int Id { get; set; }
    public int ProizvodId { get; set; }
    public Proizvod? Proizvod { get; set; }
    public string Url { get; set; } = string.Empty;
    public int Redosled { get; set; }
}
