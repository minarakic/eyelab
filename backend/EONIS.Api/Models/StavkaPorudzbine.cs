namespace EONIS.Api.Models;

// Stavka porudžbine 
// JedinicnaCena se „zamrzava“ u trenutku poručivanja
public class StavkaPorudzbine
{
    public int Id { get; set; }

    public int PorudzbinaId { get; set; }
    public Porudzbina? Porudzbina { get; set; }

    public int ProizvodId { get; set; }
    public Proizvod? Proizvod { get; set; }

    public int Kolicina { get; set; }
    public decimal JedinicnaCena { get; set; }
}
