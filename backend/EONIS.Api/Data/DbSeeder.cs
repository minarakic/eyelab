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
    }
}
