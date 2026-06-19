namespace EONIS.Api.Models;

/// <summary>
/// Stavka porudžbine – asocijativna klasa između Porudžbine i Proizvoda.
/// JedinicnaCena se „zamrzava“ u trenutku poručivanja (ne menja se kasnijom promenom cene proizvoda).
/// </summary>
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
