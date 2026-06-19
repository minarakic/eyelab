# Zadatak I – UML dijagrami sa opisima

**Projekat:** EONIS – online prodavnica naočara
**Student:** Mina Rakić, IT 29/2022

Ovaj dokument sadrži dijagram slučajeva upotrebe i dijagram klasa za sistem EONIS,
zajedno sa propratnim opisima slučajeva upotrebe i relacija između klasa, u skladu sa
projektnom specifikacijom.

---

## 1. Dijagram slučajeva upotrebe

![Dijagram slučajeva upotrebe](diagrams/use-case.png)

> Izvor (editabilan): [`diagrams/use-case.puml`](diagrams/use-case.puml) · vektorska verzija: [`diagrams/use-case.svg`](diagrams/use-case.svg)

### 1.1. Akteri

| Akter | Opis |
|-------|------|
| **Korisnik** | Krajnji korisnik prodavnice (uloga `CUSTOMER`). Pregleda i pretražuje katalog, registruje se i prijavljuje, upravlja korpom, naručuje, plaća i prati svoje porudžbine. |
| **Administrator** | Korisnik sa ulogom `ADMIN`. Upravlja katalogom (proizvodi, kategorije), korisnicima, porudžbinama i ima uvid u transakcije. |
| **Stripe** | Eksterni payment processor. Obrađuje plaćanje karticom i putem webhook-a obaveštava sistem o uplati, koja je administratoru vidljiva u pregledu transakcija. |

### 1.2. Relacije između slučajeva upotrebe

**`<<extend>>`** (opciono proširenje osnovnog toka):
- *Registracija* proširuje *Logovanje* (kada korisnik nema nalog).
- *Filtriranje i sortiranje* proširuje *Pregled svih proizvoda* (primena filtera).
- *Pretraga* proširuje *Pregled svih proizvoda* (unos pojma za pretragu).

**`<<include>>`** (obavezni deo nadređenog slučaja – nosi biznis logiku):
- *Naručivanje* uključuje *Pregled i izmena korpe* i *Plaćanje*.
- *Izmena statusa porudžbine* uključuje *Pregled porudžbina*.

### 1.3. Opisi ključnih slučajeva upotrebe

#### Dodavanje u korpu
- **Akter:** Korisnik
- **Preduslov:** Korisnik je prijavljen; proizvod je prikazan.
- **Tok:** Korisnik bira količinu i dodaje proizvod u korpu. Sistem proverava stanje na lageru —
  ako je tražena količina veća od raspoložive, akcija se odbija uz poruku. (Biznis pravilo:
  *nemogućnost dodavanja veće količine nego što je na stanju.*)

#### Naručivanje
- **Akter:** Korisnik (sekundarni: Stripe)
- **Preduslov:** Korpa nije prazna.
- **Tok:** Korisnik potvrđuje sadržaj korpe (`<<include>> Pregled i izmena korpe`), unosi adresu
  dostave i pokreće *Plaćanje* (`<<include>>`) preko Stripe-a. Po uspešnoj uplati sistem kreira
  porudžbinu i **umanjuje stanje na lageru** za poručene količine. (Biznis pravilo:
  *smanjivanje stanja nakon poručivanja.*)

#### Plaćanje
- **Akter:** Korisnik, Stripe
- **Tok:** Sistem inicira plaćanje karticom preko Stripe-a. Stripe nakon uplate šalje webhook
  obaveštenje, na osnovu koga sistem evidentira transakciju i ažurira status porudžbine.

#### Izmena statusa porudžbine
- **Akter:** Administrator
- **Tok:** Administrator pregleda porudžbine (`<<include>>`) i menja status (npr. `POSLATA`,
  `ISPORUCENA`, `OTKAZANA`).

#### Ostali slučajevi upotrebe (sažeto)

| Slučaj upotrebe | Akter | Kratak opis |
|-----------------|-------|-------------|
| Logovanje / Odjava | Korisnik | Prijava (JWT) i odjava sa sistema. |
| Registracija | Korisnik | Kreiranje naloga (uloga `CUSTOMER`). |
| Pregled svih proizvoda | Korisnik | Prikaz kataloga proizvoda. |
| Filtriranje i sortiranje | Korisnik | Sužavanje i uređivanje liste proizvoda. |
| Pretraga | Korisnik | Pronalaženje proizvoda po pojmu. |
| Pregled detalja proizvoda | Korisnik | Detaljan prikaz jednog proizvoda. |
| Izmena profila | Korisnik | Ažuriranje ličnih podataka. |
| Pregled istorije porudžbina | Korisnik | Uvid u sopstvene porudžbine i statuse. |
| Upravljanje proizvodima | Admin | CRUD nad proizvodima. |
| Upravljanje kategorijama | Admin | CRUD nad kategorijama. |
| Upravljanje korisnicima | Admin | Pregled korisnika i upravljanje nalozima. |
| Pregled transakcija | Admin | Uvid u sve uplate (preko Stripe webhook-a). |

---

## 2. Dijagram klasa

![Dijagram klasa](diagrams/class-diagram.png)

> Izvor (editabilan): [`diagrams/class-diagram.puml`](diagrams/class-diagram.puml) · vektorska verzija: [`diagrams/class-diagram.svg`](diagrams/class-diagram.svg)

Dijagram predstavlja statičku strukturu sistema – domenski model koji se preslikava u bazu
podataka (code first, Entity Framework Core). Sistem je modelovan kroz 8 međusobno povezanih
klasa, uz `Administrator` kao specijalizaciju klase `Korisnik`.

### 2.1. Opis klasa

| Klasa | Uloga u sistemu |
|-------|-----------------|
| **Korisnik** | Nalog korisnika (lični i kontakt podaci, hash lozinke, status aktivnosti). |
| **Administrator** | Specijalizacija klase `Korisnik` sa ulogom `ADMIN` (RBAC autorizacija). |
| **Kategorija** | Vrsta naočara (sunčane, dioptrijske, sportske…). |
| **Proizvod** | Artikal u prodaji (cena, stanje na lageru, dostupnost, kategorija, slika). |
| **Korpa** | Privremena korpa korisnika (jedna aktivna po korisniku). |
| **StavkaKorpe** | Asocijativna klasa između `Korpa` i `Proizvod`, nosi količinu. |
| **Porudzbina** | Kreirana narudžbina (status, ukupna cena, adresa). Metoda `izracunajUkupno()` računa zbir stavki. |
| **StavkaPorudzbine** | Asocijativna klasa između `Porudzbina` i `Proizvod`; čuva jediničnu cenu u trenutku kupovine. |
| **Transakcija** | Podaci o plaćanju (Stripe identifikator, iznos, valuta, status, potvrda webhook-a). |

### 2.2. Opis relacija između klasa

| Relacija | Kardinalnost | Tip | Opis |
|----------|--------------|-----|------|
| Korisnik ← Administrator | – | **generalizacija** | Administrator je specijalizacija korisnika (nasleđuje sve atribute). |
| Korisnik – Korpa | 1 → 1 | asocijacija | Svaki korisnik ima jednu korpu. |
| Korisnik – Porudzbina | 1 → 0..* | asocijacija | Korisnik može imati više porudžbina (ili nijednu). |
| Kategorija – Proizvod | 1 → 0..* | asocijacija | Kategorija sadrži više proizvoda; proizvod pripada jednoj kategoriji. |
| Korpa – StavkaKorpe | 1 → 0..* | asocijacija | Korpa sadrži više stavki. |
| StavkaKorpe – Proizvod | 0..* → 1 | asocijacija | Stavka korpe se odnosi na tačno jedan proizvod. |
| Porudzbina – StavkaPorudzbine | 1 → 1..* | asocijacija | Porudžbina sadrži jednu ili više stavki. |
| StavkaPorudzbine – Proizvod | 0..* → 1 | asocijacija | Stavka porudžbine se odnosi na tačno jedan proizvod. |
| Porudzbina – Transakcija | 1 → 1 | asocijacija | Svaka porudžbina ima jednu pridruženu transakciju. |

**Asocijativne klase.** `StavkaKorpe` i `StavkaPorudzbine` razrešavaju veze tipa *više-prema-više*
između korpe/porudžbine i proizvoda, jer nose dodatni atribut **količinu** (a stavka porudžbine i
**jediničnu cenu**, koja se „zamrzava“ u trenutku poručivanja kako kasnija promena cene proizvoda
ne bi uticala na već realizovane porudžbine).

**Veza sa biznis logikom.** Atribut `Proizvod.kolicina_na_stanju` je nosilac poslovnih pravila iz
specifikacije: provera pri dodavanju u korpu / poručivanju i umanjivanje nakon uspešne porudžbine.
Pošto se koristi **code first** pristup, ova pravila se realizuju u programskom kodu (servisni sloj
backend-a), a ne kroz okidače (trigger) u bazi.
