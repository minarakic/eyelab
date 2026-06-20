# Pokretanje projekta EONIS

Vodič kako da pokreneš ceo sistem lokalno (baza, backend, frontend, Stripe), kako da se
povežeš na bazu u SSMS-u i kako da pushuješ kod na Git.

## Preduslovi (već instalirano na ovom računaru)

- **.NET 8 SDK** (`dotnet --version`)
- **EF Core alat** (`dotnet ef --version`) — ako fali: `dotnet tool install --global dotnet-ef --version 8.0.*`
- **SQL Server LocalDB** (instanca `MSSQLLocalDB`)
- **Node.js + Angular CLI** (`ng version`)
- **Stripe CLI** — preuzet u `.tools/stripe.exe` (za webhook)
- Za pregled baze: **SQL Server Management Studio (SSMS)**

---

## 1. Baza podataka (SQL Server)

Baza se zove **EonisDb** i radi na **LocalDB** instanci. Kreira se automatski pri prvom
pokretanju backend-a (primenom migracija) i puni se admin nalogom i početnim kategorijama.

**Povezivanje u SSMS:**
1. Otvori SSMS → Connect
2. Server name: `(localdb)\MSSQLLocalDB`
3. Authentication: **Windows Authentication** → Connect
4. Baza je pod *Databases → EonisDb*

**Ručno kreiranje/ažuriranje baze (opciono, iz terminala):**
```powershell
cd backend\EONIS.Api
dotnet ef database update          # primeni migracije (kreira bazu)
```

**Kad promeniš model (entitete):**
```powershell
dotnet ef migrations add NazivIzmene
dotnet ef database update
```

---

## 2. Backend (ASP.NET Core) — Visual Studio

1. Otvori **`backend/EONIS.sln`** u Visual Studio-u
2. Postavi `EONIS.Api` kao startup projekat (podrazumevano jeste)
3. Pritisni **F5** (ili dugme ▶ „https")
4. Otvara se **Swagger** na `https://localhost:7023/swagger` — tu možeš da testiraš sve API rute

**Alternativa iz terminala:**
```powershell
cd backend\EONIS.Api
dotnet run
```
API sluša na `http://localhost:5036` i `https://localhost:7023`.

> Frontend zove API na `http://localhost:5036/api` (podešeno u `frontend/src/environments`).

---

## 3. Frontend (Angular) — VS Code

1. Otvori folder **`frontend`** u VS Code
2. Prvi put instaliraj zavisnosti:
   ```powershell
   npm install
   ```
3. Pokreni dev server:
   ```powershell
   ng serve
   ```
4. Otvori `http://localhost:4200`

> Da bi se podaci učitavali, backend mora da radi (Korak 2).

---

## 4. Stripe plaćanje (webhook)

Da bi plaćanje karticom radilo kraj-do-kraja, pored backend-a i frontend-a pokreni i webhook
prosleđivanje (PowerShell iz korena projekta):

```powershell
.\.tools\stripe.exe listen --forward-to http://localhost:5036/api/placanje/webhook
```

Test kartica na Stripe stranici: **4242 4242 4242 4242**, datum u budućnosti (npr. `12/34`),
CVC `123`. Detaljnije: [Stripe-Setup.md](Stripe-Setup.md).

> Stripe ključevi su u `backend/EONIS.Api/appsettings.Development.json` (taj fajl je u `.gitignore`).

---

## Nalozi za prijavu

| Uloga | Email | Lozinka |
|-------|-------|---------|
| Administrator | `admin@eonis.rs` | `Admin123!` |
| Kupac | registruj novi nalog kroz aplikaciju | — |

---

## Redosled pokretanja (ukratko)

1. (Baza se kreira sama prvim pokretanjem backend-a)
2. **Backend** → Visual Studio F5 (ili `dotnet run`)
3. **Frontend** → `ng serve` u VS Code
4. (Opciono, za plaćanje) **Stripe** → `.\.tools\stripe.exe listen ...`
5. Otvori `http://localhost:4200`

---

## Slanje koda na Git (GitHub)

Repozitorijum je već inicijalizovan i sve je commit-ovano lokalno. Da ga okačiš na GitHub:

1. Na [github.com](https://github.com) napravi **nov prazan repozitorijum** (bez README, .gitignore i licence), npr. `eonis`.
2. U terminalu iz korena projekta poveži ga i pushuj:
   ```powershell
   git remote add origin https://github.com/<tvoj-nalog>/eonis.git
   git push -u origin master
   ```
   > Ako želiš da grana bude `main` umesto `master`:
   > ```powershell
   > git branch -M main
   > git push -u origin main
   > ```

**Kasnije izmene** (svaki put kad nešto prepraviš):
```powershell
git add -A
git commit -m "opis izmene"
git push
```

> Tajne (Stripe ključevi, `appsettings.Development.json`) se NE šalju na Git — namerno su u `.gitignore`.
