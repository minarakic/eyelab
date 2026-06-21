using EONIS.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EONIS.Api.Data;

/// <summary>Inicijalno popunjavanje baze – kreira administratorski nalog ako ne postoji.</summary>
public static class DbSeeder
{
    public static async Task SeedAsync(EonisDbContext db, IConfiguration config)
    {
        await db.Database.MigrateAsync();

        var adminEmail = (config["AdminSeed:Email"] ?? "admin@eonis.rs").ToLowerInvariant();
        var adminLozinka = config["AdminSeed:Lozinka"] ?? "Admin123!";

        if (!await db.Korisnici.AnyAsync(k => k.Uloga == Uloga.ADMIN))
        {
            db.Korisnici.Add(new Korisnik
            {
                Ime = "Administrator",
                Prezime = "EONIS",
                Email = adminEmail,
                LozinkaHash = BCrypt.Net.BCrypt.HashPassword(adminLozinka),
                Uloga = Uloga.ADMIN,
                Aktivan = true
            });
            await db.SaveChangesAsync();
        }

        await SeedProizvodi(db);
    }

    private static string Slika(string tekst) =>
        $"https://placehold.co/600x400/0f766e/FFFFFF?text={Uri.EscapeDataString(tekst)}";

    /// <summary>Dodaje demo proizvode (samo one koji još ne postoje po nazivu).</summary>
    private static async Task SeedProizvodi(EonisDbContext db)
    {
        var demo = new[]
        {
            new Proizvod { Naziv = "Ray-Ban Clubmaster", KategorijaId = 1, Brend = "Ray-Ban",
                OblikOkvira = "Clubmaster", Boja = "Crna/Zlatna", VrstaStakla = "Polarizovana",
                Cena = 24000, KolicinaNaStanju = 5,
                Opis = "Ikonične sunčane naočare sa kombinacijom acetata i metala. Polarizovana stakla smanjuju blještanje." },
            new Proizvod { Naziv = "Persol PO0649", KategorijaId = 1, Brend = "Persol",
                OblikOkvira = "Kvadratne", Boja = "Braon havana", VrstaStakla = "UV zaštita",
                Cena = 31000, KolicinaNaStanju = 4,
                Opis = "Elegantne italijanske sunčane naočare ručne izrade, sa prepoznatljivim Meflecto sistemom." },
            new Proizvod { Naziv = "Oakley Holbrook", KategorijaId = 3, Brend = "Oakley",
                OblikOkvira = "Kvadratne", Boja = "Mat crna", VrstaStakla = "Polarizovana",
                Cena = 27000, KolicinaNaStanju = 6,
                Opis = "Sportske naočare lagane i izdržljive konstrukcije, idealne za aktivnosti na otvorenom." },
            new Proizvod { Naziv = "Zenni Round Metal", KategorijaId = 2, Brend = "Zenni",
                OblikOkvira = "Okrugle", Boja = "Zlatna", VrstaStakla = "Dioptrijska",
                Cena = 9000, KolicinaNaStanju = 12,
                Opis = "Pristupačne dioptrijske naočare sa tankim metalnim okruglim okvirom, retro stila." },
            new Proizvod { Naziv = "Tom Ford FT5634", KategorijaId = 2, Brend = "Tom Ford",
                OblikOkvira = "Mačje oko", Boja = "Havana", VrstaStakla = "Blue-light",
                Cena = 38000, KolicinaNaStanju = 3,
                Opis = "Luksuzne dioptrijske naočare sa filterom za plavo svetlo, savršene za rad za računarom." },
            new Proizvod { Naziv = "Acuvue Oasys (30 sočiva)", KategorijaId = 4, Brend = "Acuvue",
                Boja = "Providna", VrstaStakla = "Meka kontaktna sočiva",
                Cena = 4500, KolicinaNaStanju = 50,
                Opis = "Mesečna meka kontaktna sočiva sa visokom propustljivošću kiseonika za udobno celodnevno nošenje." },
        };

        foreach (var p in demo)
        {
            if (await db.Proizvodi.AnyAsync(x => x.Naziv == p.Naziv)) continue;
            p.UrlSlike = Slika(p.Naziv);
            // Za prvi proizvod dodajemo set slika (demo za galeriju/360°)
            if (p.Naziv == "Ray-Ban Clubmaster")
                p.Slike = Enumerable.Range(1, 6)
                    .Select(i => new SlikaProizvoda { Url = Slika($"Clubmaster {i}"), Redosled = i - 1 })
                    .ToList();
            db.Proizvodi.Add(p);
        }
        await db.SaveChangesAsync();
    }
}
