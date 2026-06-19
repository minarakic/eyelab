namespace EONIS.Api.Dtos.Common;

/// <summary>Rezultat sa paginacijom – lista stavki + metapodaci o stranicama.</summary>
public class StranicniRezultat<T>
{
    public IEnumerable<T> Stavke { get; set; } = Enumerable.Empty<T>();
    public int UkupnoStavki { get; set; }
    public int Strana { get; set; }
    public int VelicinaStrane { get; set; }
    public int UkupnoStrana => VelicinaStrane > 0
        ? (int)Math.Ceiling(UkupnoStavki / (double)VelicinaStrane)
        : 0;
}
