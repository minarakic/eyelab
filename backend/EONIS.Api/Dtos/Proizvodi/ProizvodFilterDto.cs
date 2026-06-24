namespace EONIS.Api.Dtos.Proizvodi;

//Pretraga, filtriranje, sortiranje i paginacija
public class ProizvodFilterDto
{
    /// Pojam pretrage
    public string? Pojam { get; set; }

    public int? KategorijaId { get; set; }
    public decimal? MinCena { get; set; }
    public decimal? MaxCena { get; set; }
    public bool? SamoDostupni { get; set; }

    // Atributi
    public string? Brend { get; set; }
    public string? OblikOkvira { get; set; }
    public string? Boja { get; set; }
    public string? VrstaStakla { get; set; }

    //Sortiranje: naziv, cena, datum 
    public string? SortBy { get; set; }
    public bool SortOpadajuce { get; set; }

    public int Strana { get; set; } = 1;
    public int VelicinaStrane { get; set; } = 10;
}
