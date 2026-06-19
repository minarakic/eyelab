# Zadatak III – Backend (CRUD, autentifikacija, autorizacija)

**Projekat:** EONIS – online prodavnica naočara
**Tehnologija:** ASP.NET Core 8 Web API, EF Core 8, JWT, BCrypt

## Pregled

Backend pruža REST API sa punim CRUD-om za svih 7 tabela, JWT autentifikacijom i RBAC
autorizacijom (uloge `ADMIN` i `CUSTOMER`), globalnom obradom izuzetaka i pretragom/
filtriranjem/sortiranjem/paginacijom.

## Autentifikacija i autorizacija

- **JWT** token sa `role` claim-om; lozinke heširane **BCrypt**-om.
- Zaštita ruta: `[Authorize]` (prijavljen) i `[Authorize(Roles = "ADMIN")]`.
- Seed admin nalog: `admin@eonis.rs` / `Admin123!`.

## Obrada izuzetaka

Globalni `ExceptionMiddleware` hvata sve izuzetke i vraća jedinstven JSON: `{ status, poruka }`.
Custom izuzeci → HTTP kod: `NotFoundException` (404), `BusinessException` (400),
`ConflictException` (409), `UnauthorizedAppException` (401).

## Biznis logika (code first → u kodu)

1. **Provera stanja pri dodavanju u korpu** – `KorpaController`: ne dozvoljava količinu veću od stanja.
2. **Smanjenje lagera nakon porudžbine** – `PorudzbineController`: pri checkout-u proverava stanje,
   umanjuje `KolicinaNaStanju`, „zamrzava“ jediničnu cenu i prazni korpu (atomski).

## Endpointi

### Auth (`/api/auth`)
| Metoda | Ruta | Pristup | Opis |
|--------|------|---------|------|
| POST | `/registracija` | javno | Registracija (CUSTOMER) |
| POST | `/prijava` | javno | Prijava → JWT |
| GET | `/ja` | prijavljen | Podaci o trenutnom korisniku |

### Kategorije (`/api/kategorije`)
| Metoda | Ruta | Pristup |
|--------|------|---------|
| GET | `/` , `/{id}` | javno |
| POST / PUT / DELETE | `/` , `/{id}` | ADMIN |

### Proizvodi (`/api/proizvodi`)
| Metoda | Ruta | Pristup | Opis |
|--------|------|---------|------|
| GET | `/` | javno | Pretraga/filter/sort/paginacija |
| GET | `/{id}` | javno | |
| POST / PUT / DELETE | `/` , `/{id}` | ADMIN | |

Query parametri liste: `pojam`, `kategorijaId`, `minCena`, `maxCena`, `samoDostupni`,
`sortBy` (naziv\|cena\|datum), `sortOpadajuce`, `strana`, `velicinaStrane`.

### Korpa (`/api/korpa`) – prijavljen korisnik
| Metoda | Ruta | Opis |
|--------|------|------|
| GET | `/` | Sadržaj korpe |
| POST | `/` | Dodavanje (provera stanja) |
| PUT | `/{id}` | Izmena količine |
| DELETE | `/{id}` , `/` | Uklanjanje stavke / pražnjenje |

### Porudžbine (`/api/porudzbine`)
| Metoda | Ruta | Pristup | Opis |
|--------|------|---------|------|
| POST | `/` | prijavljen | Checkout iz korpe (smanjenje lagera) |
| GET | `/moje` | prijavljen | Moje porudžbine |
| GET | `/` | ADMIN | Sve (filter `?status=`) |
| GET | `/{id}` | vlasnik/ADMIN | |
| PUT | `/{id}/status` | ADMIN | Izmena statusa |

### Transakcije (`/api/transakcije`) – ADMIN
| Metoda | Ruta | Opis |
|--------|------|------|
| GET | `/` | Sve (filter `?status=`) – kupac, proizvod, cena, količina |
| GET | `/{id}` , `/porudzbina/{id}` | |
| POST / PUT `/{id}/status` / DELETE | | CRUD (u praksi kreira Stripe webhook – Zadatak IV) |

### Korisnici (`/api/korisnici`)
| Metoda | Ruta | Pristup | Opis |
|--------|------|---------|------|
| GET | `/` , `/{id}` | ADMIN | Lista (pretraga/paginacija), detalji |
| PUT | `/{id}` | ADMIN | Izmena (uloga, status) |
| DELETE | `/{id}` | ADMIN | Brisanje (blokirano ako ima porudžbine) |
| PUT | `/profil` | prijavljen | Izmena sopstvenog profila |

## Pokretanje

```powershell
cd backend/EONIS.Api
dotnet run
```
Swagger UI: `https://localhost:<port>/swagger` (port iz `Properties/launchSettings.json`).
