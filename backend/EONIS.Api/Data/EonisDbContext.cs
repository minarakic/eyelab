using EONIS.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EONIS.Api.Data;

/// <summary>
/// EF Core kontekst baze (code first). Mapira domenske klase na 7 tabela iz projektne specifikacije.
/// </summary>
public class EonisDbContext : DbContext
{
    public EonisDbContext(DbContextOptions<EonisDbContext> options) : base(options) { }

    public DbSet<Korisnik> Korisnici => Set<Korisnik>();
    public DbSet<Kategorija> Kategorije => Set<Kategorija>();
    public DbSet<Proizvod> Proizvodi => Set<Proizvod>();
    public DbSet<SlikaProizvoda> SlikeProizvoda => Set<SlikaProizvoda>();
    public DbSet<Korpa> Korpa => Set<Korpa>();
    public DbSet<Porudzbina> Porudzbine => Set<Porudzbina>();
    public DbSet<StavkaPorudzbine> StavkePorudzbine => Set<StavkaPorudzbine>();
    public DbSet<Transakcija> Transakcije => Set<Transakcija>();
    public DbSet<Obavestenje> Obavestenja => Set<Obavestenje>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ---------- Nazivi tabela (prema specifikaciji) ----------
        modelBuilder.Entity<Korisnik>().ToTable("Korisnici");
        modelBuilder.Entity<Kategorija>().ToTable("Kategorije");
        modelBuilder.Entity<Proizvod>().ToTable("Proizvodi");
        modelBuilder.Entity<SlikaProizvoda>().ToTable("SlikeProizvoda");
        modelBuilder.Entity<Korpa>().ToTable("Korpa");
        modelBuilder.Entity<Porudzbina>().ToTable("Porudzbine");
        modelBuilder.Entity<StavkaPorudzbine>().ToTable("StavkePorudzbine");
        modelBuilder.Entity<Transakcija>().ToTable("Transakcije");
        modelBuilder.Entity<Obavestenje>().ToTable("Obavestenja");

        // ---------- Korisnik ----------
        modelBuilder.Entity<Korisnik>(e =>
        {
            e.Property(k => k.Ime).IsRequired().HasMaxLength(100);
            e.Property(k => k.Prezime).IsRequired().HasMaxLength(100);
            e.Property(k => k.Email).IsRequired().HasMaxLength(256);
            e.Property(k => k.LozinkaHash).IsRequired();
            e.Property(k => k.Telefon).HasMaxLength(30);
            e.Property(k => k.Adresa).HasMaxLength(300);
            e.Property(k => k.Uloga).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(k => k.Email).IsUnique();
        });

        // ---------- Kategorija ----------
        modelBuilder.Entity<Kategorija>(e =>
        {
            e.Property(k => k.Naziv).IsRequired().HasMaxLength(100);
            e.Property(k => k.Opis).HasMaxLength(500);
            e.Property(k => k.UrlSlike).HasMaxLength(500);
            e.HasIndex(k => k.Naziv).IsUnique();
        });

        // ---------- Proizvod ----------
        modelBuilder.Entity<Proizvod>(e =>
        {
            e.Property(p => p.Naziv).IsRequired().HasMaxLength(200);
            e.Property(p => p.Opis).HasMaxLength(2000);
            e.Property(p => p.UrlSlike).HasMaxLength(500);
            e.Property(p => p.Brend).HasMaxLength(100);
            e.Property(p => p.OblikOkvira).HasMaxLength(100);
            e.Property(p => p.Boja).HasMaxLength(60);
            e.Property(p => p.VrstaStakla).HasMaxLength(100);
            e.Property(p => p.Cena).HasPrecision(18, 2);

            e.HasOne(p => p.Kategorija)
                .WithMany(k => k.Proizvodi)
                .HasForeignKey(p => p.KategorijaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ---------- SlikaProizvoda ----------
        modelBuilder.Entity<SlikaProizvoda>(e =>
        {
            e.Property(s => s.Url).IsRequired().HasMaxLength(1000);
            e.HasOne(s => s.Proizvod)
                .WithMany(p => p.Slike)
                .HasForeignKey(s => s.ProizvodId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ---------- Korpa (stavke korpe) ----------
        modelBuilder.Entity<Korpa>(e =>
        {
            e.HasOne(s => s.Korisnik)
                .WithMany(k => k.StavkeKorpe)
                .HasForeignKey(s => s.KorisnikId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(s => s.Proizvod)
                .WithMany(p => p.StavkeKorpe)
                .HasForeignKey(s => s.ProizvodId)
                .OnDelete(DeleteBehavior.Restrict);

            // Jedan proizvod se u korpi istog korisnika pojavljuje najviše jednom
            e.HasIndex(s => new { s.KorisnikId, s.ProizvodId }).IsUnique();
        });

        // ---------- Porudzbina ----------
        modelBuilder.Entity<Porudzbina>(e =>
        {
            e.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(p => p.UkupnaCena).HasPrecision(18, 2);
            e.Property(p => p.AdresaDostave).IsRequired().HasMaxLength(300);
            e.Property(p => p.StripeSessionId).HasMaxLength(200);

            e.HasOne(p => p.Korisnik)
                .WithMany(k => k.Porudzbine)
                .HasForeignKey(p => p.KorisnikId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ---------- StavkaPorudzbine ----------
        modelBuilder.Entity<StavkaPorudzbine>(e =>
        {
            e.Property(s => s.JedinicnaCena).HasPrecision(18, 2);

            e.HasOne(s => s.Porudzbina)
                .WithMany(p => p.Stavke)
                .HasForeignKey(s => s.PorudzbinaId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(s => s.Proizvod)
                .WithMany(p => p.StavkePorudzbine)
                .HasForeignKey(s => s.ProizvodId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ---------- Transakcija (1:1 sa porudžbinom) ----------
        modelBuilder.Entity<Transakcija>(e =>
        {
            e.Property(t => t.Iznos).HasPrecision(18, 2);
            e.Property(t => t.Valuta).IsRequired().HasMaxLength(3);
            e.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(t => t.StripePaymentId).HasMaxLength(200);

            e.HasOne(t => t.Porudzbina)
                .WithOne(p => p.Transakcija)
                .HasForeignKey<Transakcija>(t => t.PorudzbinaId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ---------- Obavestenje (zahtev za obaveštenje o dostupnosti) ----------
        modelBuilder.Entity<Obavestenje>(e =>
        {
            e.HasOne(o => o.Korisnik).WithMany()
                .HasForeignKey(o => o.KorisnikId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(o => o.Proizvod).WithMany()
                .HasForeignKey(o => o.ProizvodId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(o => new { o.KorisnikId, o.ProizvodId });
        });

        // ---------- Seed početnih kategorija ----------
        modelBuilder.Entity<Kategorija>().HasData(
            new Kategorija { Id = 1, Naziv = "Sunčane naočare", Opis = "Naočare za sunce sa UV zaštitom" },
            new Kategorija { Id = 2, Naziv = "Dioptrijske naočare", Opis = "Naočare sa dioptrijskim staklima" },
            new Kategorija { Id = 3, Naziv = "Sportske naočare", Opis = "Naočare za sport i aktivnosti" },
            new Kategorija { Id = 4, Naziv = "Kontaktna sočiva", Opis = "Meka i tvrda kontaktna sočiva" }
        );
    }
}
