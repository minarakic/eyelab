# Zadatak II – Baza podataka (code first, EF Core)

**Projekat:** EONIS – online prodavnica naočara

## Pristup

Korišćen je **code first** pristup sa **Entity Framework Core 8** i **SQL Server** bazom.
Domenske klase (C#) su izvor istine, a baza se generiše iz njih putem **migracija**. Pošto je
pristup code first, biznis logika se realizuje **kroz programski kod** (servisni sloj), a ne
kroz okidače (trigger) u bazi.

## Tehnologije i alati

- ASP.NET Core 8 Web API (`backend/EONIS.Api`)
- Entity Framework Core 8 (`Microsoft.EntityFrameworkCore.SqlServer`, `Design`, `Tools`)
- SQL Server LocalDB (`(localdb)\MSSQLLocalDB`, baza `EonisDb`)

## Tabele (7 tabela iz specifikacije)

| Tabela | Klasa | Opis |
|--------|-------|------|
| `Korisnici` | `Korisnik` | Nalozi korisnika; kolona `Uloga` (ADMIN/CUSTOMER) nosi RBAC. |
| `Kategorije` | `Kategorija` | Vrste naočara. |
| `Proizvodi` | `Proizvod` | Artikli; `KolicinaNaStanju` je nosilac biznis logike o lageru. |
| `Korpa` | `Korpa` | Stavke korpe (korisnik + proizvod + količina). |
| `Porudzbine` | `Porudzbina` | Porudžbine sa statusom i ukupnom cenom. |
| `StavkePorudzbine` | `StavkaPorudzbine` | Stavke porudžbine; čuvaju jediničnu cenu u trenutku kupovine. |
| `Transakcije` | `Transakcija` | Plaćanja (Stripe podaci, status, potvrda webhook-a). |

## Ključna konfiguracija (Fluent API)

- **Enumi** (`Uloga`, `StatusPorudzbine`, `StatusTransakcije`) čuvaju se kao tekst (`string`).
- **decimal** kolone (cene, iznosi) imaju preciznost `(18, 2)`.
- **Jedinstveni indeksi**: `Korisnici.Email`, `Kategorije.Naziv`, `Korpa(KorisnikId, ProizvodId)`.
- **1:1** veza `Porudzbina` ↔ `Transakcija`.
- **Delete behavior**: kaskadno brisanje stavki uz porudžbinu/korpu; `Restrict` tamo gde bi se
  narušila istorija (proizvod u porudžbini, porudžbine korisnika).
- **Seed**: tri početne kategorije (sunčane, dioptrijske, sportske).

## Biznis logika (realizuje se kroz kod – Zadatak III)

Pravila iz specifikacije vezana su za kolonu `Proizvod.KolicinaNaStanju`:

1. **Nemogućnost dodavanja u korpu veće količine nego što je na stanju** – proverava se u
   servisnom sloju pri dodavanju u korpu i pri kreiranju porudžbine.
2. **Smanjivanje stanja na lageru nakon poručivanja** – nakon uspešne porudžbine, količina na
   stanju se umanjuje za poručene količine.

## Komande

```powershell
# iz foldera backend/EONIS.Api
dotnet ef migrations add NazivMigracije   # kreiranje nove migracije
dotnet ef database update                 # primena migracija na bazu
dotnet ef migrations remove               # uklanjanje poslednje (neprimenjene) migracije
```
