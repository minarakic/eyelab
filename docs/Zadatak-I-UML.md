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
| **Gost (neregistrovani)** | Posetilac koji nije prijavljen. Može da pregleda i pretražuje katalog, da se registruje i prijavi. |
| **Kupac (CUSTOMER)** | Prijavljeni korisnik sa ulogom `CUSTOMER`. Nasleđuje sve mogućnosti Gosta i dodatno upravlja korpom, kreira porudžbine i plaća. |
| **Administrator (ADMIN)** | Prijavljeni korisnik sa ulogom `ADMIN`. Nasleđuje mogućnosti Gosta i upravlja katalogom, korisnicima, porudžbinama i transakcijama. |
| **Stripe (payment processor)** | Eksterni sistemski akter. Obrađuje plaćanje karticom i putem webhook-a obaveštava sistem o statusu uplate. |

Relacija generalizacije (`Kupac --|> Gost`, `Administrator --|> Gost`) označava da prijavljeni
korisnici imaju sve mogućnosti gosta plus dodatne, specifične za svoju ulogu.

### 1.2. Ključni poslovni procesi (biznis logika)

Biznis logika sistema modelovana je kroz `<<include>>` relacije, jer se ti koraci **uvek**
izvršavaju kao deo nadređenog slučaja upotrebe:

- **Provera dostupnosti na stanju** — uključena je u *Dodavanje proizvoda u korpu* i u
  *Kreiranje porudžbine*. Sprečava dodavanje/poručivanje veće količine nego što je na lageru.
- **Smanjenje stanja na lageru** — uključeno u *Kreiranje porudžbine*; nakon uspešne
  porudžbine količina proizvoda na stanju se umanjuje za poručenu količinu.
- **Plaćanje karticom** — uključeno u *Kreiranje porudžbine* i povezano sa eksternim
  akterom *Stripe*.

### 1.3. Opisi slučajeva upotrebe (detaljni scenariji)

#### UC1 – Dodavanje proizvoda u korpu
- **Akter:** Kupac
- **Preduslov:** Korisnik je prijavljen; proizvod je prikazan.
- **Osnovni tok:**
  1. Kupac na stranici proizvoda bira količinu i klikne „Dodaj u korpu“.
  2. Sistem **proverava dostupnost na stanju** (`<<include>>`).
  3. Ako je tražena količina ≤ raspoloživa, proizvod se dodaje u korpu (ili se uvećava
     postojeća stavka) i prikazuje se potvrda.
- **Alternativni tok (2a):** Tražena količina je veća od raspoložive → sistem odbija akciju
  i prikazuje poruku o nedovoljnoj količini na stanju.
- **Postuslov:** Korpa sadrži odabrani proizvod u dozvoljenoj količini.

#### UC2 – Kreiranje porudžbine (checkout)
- **Akter:** Kupac (sekundarni: Stripe)
- **Preduslov:** Korpa nije prazna; korisnik je prijavljen.
- **Osnovni tok:**
  1. Kupac otvara korpu i pokreće checkout, unosi adresu dostave.
  2. Sistem ponovo **proverava dostupnost na stanju** za sve stavke (`<<include>>`).
  3. Sistem inicira **Plaćanje karticom** preko Stripe-a (`<<include>>`).
  4. Po uspešnoj uplati sistem kreira porudžbinu, **smanjuje stanje na lageru** (`<<include>>`)
     i prazni korpu.
- **Alternativni tokovi:**
  - *2a:* Neka stavka više nije dostupna → porudžbina se prekida uz obaveštenje.
  - *3a:* Plaćanje nije uspešno → porudžbina se ne kreira, stanje se ne menja.
- **Postuslov:** Kreirana porudžbina sa statusom `PLACENA`; evidentirana transakcija.

#### UC3 – Obrada Stripe webhook obaveštenja
- **Akter:** Stripe (sistemski)
- **Osnovni tok:**
  1. Stripe nakon uplate šalje webhook događaj sistemu.
  2. Sistem verifikuje potpis događaja i **evidentira transakciju** (`<<include>>`)
     sa podacima: proizvod(i), cena, količina, kupac, Stripe identifikator.
  3. Status povezane porudžbine se ažurira.
- **Postuslov:** Transakcija je vidljiva administratoru u njegovom panelu.

#### UC4 – Upravljanje proizvodima (CRUD)
- **Akter:** Administrator
- **Opis:** Administrator dodaje, menja, briše i pregleda proizvode (uključujući cenu,
  kategoriju, sliku i stanje na lageru). Brisanje proizvoda koji je deo postojećih
  porudžbina obrađuje se kontrolisano (npr. soft-delete / zabrana).

#### Ostali slučajevi upotrebe (sažeto)

| Slučaj upotrebe | Akter | Kratak opis |
|-----------------|-------|-------------|
| Pregled proizvoda | Gost | Prikaz kataloga proizvoda sa detaljima. |
| Pretraga / filtriranje / sortiranje / paginacija | Gost | Pronalaženje proizvoda po kriterijumima (kategorija, cena, naziv…). |
| Registracija | Gost | Kreiranje naloga (uloga `CUSTOMER`). |
| Prijava (login) | Gost | Autentifikacija i izdavanje JWT tokena. |
| Upravljanje korpom | Kupac | Pregled, izmena količine i uklanjanje stavki iz korpe. |
| Pregled sopstvenih porudžbina | Kupac | Uvid u istoriju i status svojih porudžbina. |
| Upravljanje profilom | Kupac | Izmena ličnih podataka i adrese. |
| Upravljanje kategorijama (CRUD) | Admin | Održavanje liste kategorija naočara. |
| Upravljanje korisnicima | Admin | Pregled korisnika i upravljanje ulogama. |
| Pregled svih porudžbina i izmena statusa | Admin | Praćenje i ažuriranje statusa porudžbina. |
| Pregled transakcija | Admin | Uvid u sve uplate i njihove detalje. |

---

## 2. Dijagram klasa

![Dijagram klasa](diagrams/class-diagram.png)

> Izvor (editabilan): [`diagrams/class-diagram.puml`](diagrams/class-diagram.puml) · vektorska verzija: [`diagrams/class-diagram.svg`](diagrams/class-diagram.svg)

Dijagram predstavlja statičku strukturu sistema – domenski model koji se preslikava u
bazu podataka (code first, Entity Framework Core).

### 2.1. Klase (entiteti)

| Klasa | Uloga u sistemu |
|-------|-----------------|
| **Korisnik** | Nalog korisnika (lični i kontakt podaci, hash lozinke, uloga). |
| **Uloga** *(enum)* | `ADMIN` ili `CUSTOMER` – osnova za RBAC autorizaciju. |
| **Kategorija** | Vrsta naočara (sunčane, dioptrijske, sportske…). |
| **Proizvod** | Artikal u prodaji (cena, stanje na lageru, slika, kategorija). |
| **Korpa** | Privremena korpa korisnika (najviše jedna aktivna po korisniku). |
| **StavkaKorpe** | Asocijativna klasa između Korpe i Proizvoda (sa količinom). |
| **Porudzbina** | Kreirana narudžbina (status, ukupna cena, adresa dostave). |
| **StavkaPorudzbine** | Asocijativna klasa između Porudžbine i Proizvoda; čuva jediničnu cenu u trenutku kupovine. |
| **Transakcija** | Podaci o plaćanju (Stripe identifikator, iznos, valuta, status). |
| **StatusPorudzbine** *(enum)* | `KREIRANA`, `PLACENA`, `POSLATA`, `ISPORUCENA`, `OTKAZANA`. |
| **StatusTransakcije** *(enum)* | `NA_CEKANJU`, `USPESNA`, `NEUSPESNA`. |

### 2.2. Opisi relacija između klasa

| Relacija | Kardinalnost | Tip | Opis |
|----------|--------------|-----|------|
| Korisnik – Uloga | 1 → 1 | asocijacija | Svaki korisnik ima tačno jednu ulogu. |
| Korisnik – Korpa | 1 → 0..1 | asocijacija | Korisnik poseduje najviše jednu aktivnu korpu. |
| Korisnik – Porudzbina | 1 → 0..* | asocijacija | Korisnik može imati više porudžbina (ili nijednu). |
| Kategorija – Proizvod | 1 → 0..* | asocijacija | Kategorija sadrži više proizvoda; proizvod pripada jednoj kategoriji. |
| Korpa – StavkaKorpe | 1 → 0..* | **kompozicija** | Stavke ne postoje bez korpe; brisanjem korpe brišu se i stavke. |
| StavkaKorpe – Proizvod | 0..* → 1 | asocijacija | Stavka korpe se odnosi na tačno jedan proizvod. |
| Porudzbina – StavkaPorudzbine | 1 → 1..* | **kompozicija** | Porudžbina sadrži jednu ili više stavki; ne postoje bez porudžbine. |
| StavkaPorudzbine – Proizvod | 0..* → 1 | asocijacija | Stavka porudžbine se odnosi na tačno jedan proizvod. |
| Porudzbina – Transakcija | 1 → 1 | asocijacija | Svaka porudžbina ima jednu pridruženu transakciju (Stripe uplata). |

**Asocijativne klase.** `StavkaKorpe` i `StavkaPorudzbine` razrešavaju veze tipa *više-prema-više*
između korpe/porudžbine i proizvoda, jer nose dodatni atribut **količinu** (a stavka porudžbine i
**jediničnu cenu**, koja se „zamrzava“ u trenutku poručivanja kako kasnija promena cene proizvoda
ne bi uticala na već realizovane porudžbine).

**Veza sa biznis logikom.** Atribut `Proizvod.KolicinaNaStanju` je nosilac poslovnih pravila iz
specifikacije: provera pri dodavanju u korpu/poručivanju i umanjivanje nakon uspešne porudžbine.
Pošto se koristi **code first** pristup, ova pravila se realizuju u programskom kodu (servisni sloj
backend-a), a ne kroz okidače (trigger) u bazi.
