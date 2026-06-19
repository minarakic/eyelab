# EONIS – Online prodavnica naočara

Veb prodavnica naočara razvijena kao predispitna obaveza iz predmeta
*Eksploatacija, održavanje i nadogradnja informacionih sistema 2025/26*.

## Tehnološki stek

| Sloj            | Tehnologija                                   |
|-----------------|-----------------------------------------------|
| Backend         | ASP.NET Core (REST API, C#)                   |
| Frontend        | Angular + TypeScript                          |
| Baza podataka   | SQL Server (Entity Framework Core, code first)|
| Autentifikacija | JWT + RBAC (uloge `ADMIN`, `CUSTOMER`)        |
| Plaćanje        | Stripe (test mode, webhook)                   |

## Struktura repozitorijuma

```
eonis/
├── backend/      # ASP.NET Core projekat (REST API)
├── frontend/     # Angular projekat (SPA)
├── docs/         # Dokumentacija
│   └── diagrams/ # UML dijagrami (use case, dijagram klasa)
├── .gitignore
└── README.md
```

## Zadaci (prema projektnoj specifikaciji)

- **Zadatak I** – Dijagram slučajeva upotrebe i dijagram klasa sa opisima → `docs/`
- **Zadatak II** – Baza podataka (code first, EF Core, biznis logika kroz kod) → `backend/`
- **Zadatak III** – Backend CRUD operacije + autentifikacija/autorizacija (RBAC) → `backend/`
- **Zadatak IV** – Frontend (Angular) + Stripe payment + webhook → `frontend/`
- **Zadatak V** – Projektna dokumentacija → `docs/`

## Pokretanje

> Uputstva za pokretanje backend-a i frontend-a biće dodata kako projekat bude napredovao.

### Backend
```bash
cd backend
dotnet run
```

### Frontend
```bash
cd frontend
npm install
ng serve
```
