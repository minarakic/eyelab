# Backend – EONIS (ASP.NET Core REST API)

Ovde će se nalaziti ASP.NET Core projekat (REST API, C#) sa Entity Framework Core
(code first) i SQL Server bazom.

Sadržaće:
- Modele (entitete): Korisnici, Proizvodi, Kategorije, Korpa, Porudžbine,
  Stavke porudžbine, Transakcije
- DbContext i EF Core migracije (code first)
- CRUD kontrolere za sve tabele
- JWT autentifikaciju + autorizaciju (RBAC: `ADMIN`, `CUSTOMER`)
- Stripe integraciju (payment + webhook)
- Biznis logiku (provera stanja, smanjivanje zaliha nakon porudžbine)

> Projekat će biti generisan u narednim koracima (Zadatak II i III).
