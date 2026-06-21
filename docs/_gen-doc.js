const fs = require('fs');
const path = require('path');
const {
  Document, Packer, Paragraph, TextRun, Table, TableRow, TableCell, ImageRun,
  AlignmentType, LevelFormat, HeadingLevel, BorderStyle, WidthType, ShadingType,
  TableOfContents, PageBreak, Footer, PageNumber
} = require('docx');

const DIAG = path.join(__dirname, 'diagrams');
const SHOTS = path.join(__dirname, 'screenshots');
const OUT = path.join(__dirname, 'Oko-Sveta-Projektna-dokumentacija.docx');

// ---- helpers ----
const CONTENT_W = 9026; // A4, 1" margine
const p = (text, opts = {}) => new Paragraph({ spacing: { after: 120, line: 276 }, children: [new TextRun({ text, ...opts })] });
const h1 = (text) => new Paragraph({ heading: HeadingLevel.HEADING_1, children: [new TextRun(text)] });
const h2 = (text) => new Paragraph({ heading: HeadingLevel.HEADING_2, children: [new TextRun(text)] });
const bullet = (text) => new Paragraph({ numbering: { reference: 'b', level: 0 }, spacing: { after: 60 }, children: [new TextRun(text)] });
const spacer = () => new Paragraph({ children: [new TextRun('')] });

function img(file, w) {
  const data = fs.readFileSync(path.join(DIAG, file));
  // zadrži aspekt
  const dims = { 'use-case.png': [853, 1238], 'class-diagram.png': [809, 1195] }[file];
  const h = Math.round(w * dims[1] / dims[0]);
  return new Paragraph({
    alignment: AlignmentType.CENTER,
    spacing: { before: 120, after: 80 },
    children: [new ImageRun({ type: 'png', data, transformation: { width: w, height: h },
      altText: { title: file, description: file, name: file } })]
  });
}

const caption = (text) => new Paragraph({ alignment: AlignmentType.CENTER, spacing: { after: 160 },
  children: [new TextRun({ text, italics: true, size: 20, color: '666666' })] });

// screenshot (svi su 1366x900) sa okvirom
function shot(file, w) {
  const data = fs.readFileSync(path.join(SHOTS, file));
  const h = Math.round(w * 900 / 1366);
  return new Paragraph({
    alignment: AlignmentType.CENTER,
    spacing: { before: 120, after: 80 },
    children: [new ImageRun({ type: 'png', data, transformation: { width: w, height: h },
      altText: { title: file, description: file, name: file } })]
  });
}

// ---- tabele ----
const bd = { style: BorderStyle.SINGLE, size: 1, color: 'BBBBBB' };
const borders = { top: bd, bottom: bd, left: bd, right: bd };
function table(headers, rows, widths) {
  const mk = (text, isH, w) => new TableCell({
    borders, width: { size: w, type: WidthType.DXA },
    margins: { top: 60, bottom: 60, left: 110, right: 110 },
    shading: isH ? { fill: 'D5E2F2', type: ShadingType.CLEAR } : undefined,
    children: [new Paragraph({ children: [new TextRun({ text, bold: !!isH, size: 20 })] })]
  });
  const headRow = new TableRow({ tableHeader: true, children: headers.map((t, i) => mk(t, true, widths[i])) });
  const bodyRows = rows.map(r => new TableRow({ children: r.map((t, i) => mk(String(t), false, widths[i])) }));
  return new Table({ width: { size: CONTENT_W, type: WidthType.DXA }, columnWidths: widths, rows: [headRow, ...bodyRows] });
}

// ---- naslovna ----
const titleBlock = [
  new Paragraph({ alignment: AlignmentType.CENTER, spacing: { before: 600, after: 0 },
    children: [new TextRun({ text: 'Univerzitet u Novom Sadu — Fakultet tehničkih nauka', size: 22 })] }),
  new Paragraph({ alignment: AlignmentType.CENTER, spacing: { after: 1200 },
    children: [new TextRun({ text: 'Departman za industrijsko inženjerstvo i menadžment', size: 22 })] }),
  new Paragraph({ alignment: AlignmentType.CENTER, spacing: { after: 60 },
    children: [new TextRun({ text: 'Oko Sveta', bold: true, size: 64, color: '0F766E' })] }),
  new Paragraph({ alignment: AlignmentType.CENTER, spacing: { after: 400 },
    children: [new TextRun({ text: 'Online prodavnica naočara', size: 36 })] }),
  new Paragraph({ alignment: AlignmentType.CENTER, spacing: { after: 1000 },
    children: [new TextRun({ text: 'PROJEKTNA DOKUMENTACIJA', bold: true, size: 30, color: '444444' })] }),
  new Paragraph({ alignment: AlignmentType.CENTER, spacing: { after: 40 },
    children: [new TextRun({ text: 'Predmet: Eksploatacija, održavanje i nadogradnja informacionih sistema 2025/26', size: 22 })] }),
  new Paragraph({ alignment: AlignmentType.CENTER, spacing: { after: 40 },
    children: [new TextRun({ text: 'Student: Mina Rakić, IT 29/2022', size: 22 })] }),
  new Paragraph({ alignment: AlignmentType.CENTER, spacing: { after: 40 },
    children: [new TextRun({ text: 'Profesor: dr Teodora Vučković     Asistent: Anđela Todorić', size: 22 })] }),
  new Paragraph({ alignment: AlignmentType.CENTER, spacing: { before: 1000 },
    children: [new TextRun({ text: 'Novi Sad, 2026.', size: 22 })] }),
  new Paragraph({ children: [new PageBreak()] })
];

// ---- TOC ----
const tocBlock = [
  new Paragraph({ heading: HeadingLevel.HEADING_1, children: [new TextRun('Sadržaj')] }),
  new TableOfContents('Sadržaj', { hyperlink: true, headingStyleRange: '1-2' }),
  new Paragraph({ children: [new PageBreak()] })
];

// ================= SADRŽAJ =================
const body = [];

// 1. Opis realnog sistema
body.push(h1('1. Opis realnog sistema'));
body.push(p('Oko Sveta je informacioni sistem za online prodaju naočara, kontaktnih sočiva i prateće optičke opreme. Predstavlja veb prodavnicu (e-commerce sistem) koja korisnicima omogućava pregled asortimana, naprednu pretragu i filtriranje proizvoda (po kategoriji, brendu, obliku okvira, boji, vrsti stakla i ceni), dodavanje u korpu, kreiranje porudžbina i bezbedno online plaćanje karticom, dok administratoru omogućava upravljanje katalogom, porudžbinama, uvid u finansijske transakcije i zahteve za obaveštenja o dostupnosti.'));
body.push(p('Sistem je razvijen u okviru predmeta Eksploatacija, održavanje i nadogradnja informacionih sistema (EONIS).'));
body.push(p('Razvoj elektronske trgovine poslednjih godina beleži stabilan rast, a sve veći broj kupaca bira online kupovinu zbog dostupnosti, uštede vremena i mogućnosti kupovine u bilo kom trenutku. Prodaja naočara, kao specifičan segment optičke industrije, takođe se sve više seli u online okruženje. Cilj prodavnice Oko Sveta je da i manjoj optičarskoj radnji omogući savremen, bezbedan i skalabilan kanal prodaje.'));
body.push(p('U sistemu se prepoznaju sledeći akteri:'));
body.push(bullet('Korisnik (CUSTOMER) — registruje se i prijavljuje, pregleda i pretražuje katalog, upravlja korpom, kreira porudžbine, plaća karticom i prati svoje porudžbine.'));
body.push(bullet('Administrator (ADMIN) — upravlja proizvodima i kategorijama, pregleda sve porudžbine i menja njihove statuse, te ima uvid u transakcije.'));
body.push(bullet('Stripe (payment processor) — eksterni sistem koji obrađuje plaćanje karticom i putem webhook-a obaveštava sistem o uspešnoj uplati.'));
body.push(p('Ključni poslovni procesi su: registracija i prijava korisnika, pregled i pretraga proizvoda, upravljanje korpom (uz proveru stanja na lageru), kreiranje porudžbine i plaćanje, kao i automatsko umanjenje stanja na lageru i evidentiranje transakcije nakon uspešne uplate.'));

// 2. Korišćene tehnologije
body.push(h1('2. Korišćene tehnologije'));
body.push(p('Sistem je realizovan kao moderna troslojna veb aplikacija sa jasno odvojenim frontend i backend delom koji komuniciraju preko REST API-ja.'));
body.push(table(
  ['Sloj / namena', 'Tehnologija'],
  [
    ['Backend (REST API)', 'ASP.NET Core 8 (C#)'],
    ['ORM / pristup podacima', 'Entity Framework Core 8 (code first)'],
    ['Baza podataka', 'Microsoft SQL Server (LocalDB)'],
    ['Autentifikacija / autorizacija', 'JWT token + BCrypt (heširanje lozinki), RBAC (ADMIN/CUSTOMER)'],
    ['Plaćanje', 'Stripe (test mode, Checkout + webhook)'],
    ['Frontend (SPA)', 'Angular 20 + TypeScript'],
    ['Dokumentacija API-ja', 'Swagger / OpenAPI'],
    ['Verzionisanje koda', 'Git'],
  ],
  [3400, 5626]
));
body.push(spacer());
body.push(p('ASP.NET Core je izabran zbog stabilnosti, podrške za REST API i ugrađenih mehanizama za autentifikaciju i autorizaciju. Angular pruža modularnu arhitekturu i tipsku bezbednost kroz TypeScript, dok SQL Server obezbeđuje pouzdan relacioni model i transakcionu obradu. Za plaćanje je izabran Stripe zbog jednostavne integracije i pouzdanog webhook mehanizma.'));

// 3. UML dijagrami
body.push(h1('3. UML dijagrami'));
body.push(h2('3.1. Dijagram slučajeva upotrebe'));
body.push(p('Dijagram slučajeva upotrebe prikazuje ključne poslovne procese sistema i interakciju aktera (Korisnik, Administrator, Stripe) sa sistemom. Biznis logika je modelovana kroz include relacije: naručivanje uključuje pregled korpe i plaćanje, a plaćanje je povezano sa eksternim akterom Stripe.'));
body.push(img('use-case.png', 360));
body.push(caption('Slika 1: Dijagram slučajeva upotrebe'));
body.push(h2('3.2. Dijagram klasa'));
body.push(p('Dijagram klasa predstavlja statičku strukturu sistema — domenski model koji se preslikava u bazu podataka. Sistem je modelovan kroz sedam entiteta, uz Administratora kao specijalizaciju Korisnika. Asocijativne klase (Korpa i StavkaPorudzbine) razrešavaju veze tipa više-prema-više i nose dodatne atribute (količinu, odnosno jediničnu cenu).'));
body.push(img('class-diagram.png', 360));
body.push(caption('Slika 2: Dijagram klasa'));

// 4. Baza podataka
body.push(h1('4. Baza podataka'));
body.push(p('Za rad sa bazom korišćen je code first pristup uz Entity Framework Core. To znači da su domenske klase (C# modeli) izvor istine, a struktura baze se generiše iz njih putem migracija (komandama dotnet ef migrations add i dotnet ef database update). Pošto je pristup code first, biznis logika sistema realizovana je kroz programski kod (servisni/aplikacioni sloj), a ne kroz okidače (trigere) u bazi.'));
body.push(p('Bazu čini sedam osnovnih tabela iz projektne specifikacije, uz dve dodatne tabele uvedene radi proširenih funkcionalnosti (slike proizvoda i zahtevi za obaveštenja):'));
body.push(table(
  ['Tabela', 'Opis'],
  [
    ['Korisnici', 'Nalozi korisnika; kolona Uloga (ADMIN/CUSTOMER) nosi RBAC autorizaciju.'],
    ['Kategorije', 'Vrste proizvoda (sunčane, dioptrijske, sportske naočare, kontaktna sočiva).'],
    ['Proizvodi', 'Artikli (brend, oblik okvira, boja, vrsta stakla); KolicinaNaStanju nosi biznis logiku o lageru.'],
    ['Korpa', 'Stavke korpe — povezuje korisnika i proizvod sa količinom.'],
    ['Porudzbine', 'Porudžbine sa statusom, ukupnom cenom i adresom dostave.'],
    ['StavkePorudzbine', 'Stavke porudžbine; čuvaju jediničnu cenu u trenutku kupovine.'],
    ['Transakcije', 'Plaćanja — Stripe identifikatori, iznos, status, potvrda webhook-a.'],
    ['SlikeProizvoda', 'Više slika po proizvodu (galerija / 360° prikaz), uređene po redosledu.'],
    ['Obavestenja', 'Zahtevi kupaca da budu obavešteni kada proizvod ponovo bude dostupan.'],
  ],
  [2600, 6426]
));
body.push(spacer());
body.push(p('Integritet podataka obezbeđen je stranim ključevima i jedinstvenim indeksima (npr. jedinstven email korisnika i jedinstven naziv kategorije). Enumeracije (uloga i statusi) čuvaju se kao tekst, a novčane vrednosti sa preciznošću (18,2). Veza između porudžbine i transakcije je jedan-na-jedan.'));

// 5. Opis predloženog rešenja
body.push(h1('5. Opis predloženog rešenja'));
body.push(h2('5.1. Arhitektura'));
body.push(p('Sistem se zasniva na troslojnoj arhitekturi: prezentacioni sloj (Angular SPA), aplikacioni sloj (ASP.NET Core REST API) i sloj podataka (SQL Server). Ovakva podela obezbeđuje jasnu odgovornost slojeva, lakše testiranje i nezavisno skaliranje.'));
body.push(h2('5.2. Backend'));
body.push(p('Backend je organizovan po resursima kroz kontrolere (Auth, Korisnici, Kategorije, Proizvodi, Korpa, Porudzbine, Transakcije, Placanje). Za svaku tabelu realizovane su CRUD operacije. Komunikacija se odvija preko DTO objekata (umesto direktnog izlaganja entiteta), a svi izuzeci se obrađuju centralizovano kroz globalni middleware koji vraća jedinstven JSON odgovor sa statusom i porukom.'));
body.push(h2('5.3. Autentifikacija i autorizacija'));
body.push(p('Autentifikacija je realizovana putem JWT tokena; lozinke se čuvaju heširane (BCrypt). Autorizacija je zasnovana na ulogama (RBAC) — zaštićene rute zahtevaju prijavu, a administratorske operacije su dostupne samo ulozi ADMIN. Token sadrži ulogu korisnika, koja se na frontend-u koristi za prikaz odgovarajućih opcija i zaštitu ruta (guard-ovi).'));
body.push(h2('5.4. Biznis logika'));
body.push(p('Dva ključna poslovna pravila realizovana su u kodu:'));
body.push(bullet('Provera stanja pri dodavanju u korpu — nije moguće dodati veću količinu nego što je dostupno na lageru.'));
body.push(bullet('Smanjenje stanja na lageru nakon poručivanja — nakon uspešne uplate, količina na lageru se umanjuje za poručene količine, a jedinična cena se „zamrzava“ u stavkama porudžbine.'));
body.push(h2('5.5. Pretraga, filtriranje, sortiranje i paginacija'));
body.push(p('Lista proizvoda podržava pretragu po pojmu, filtriranje (po kategoriji, brendu, obliku okvira, boji, vrsti stakla, cenovnom rasponu i dostupnosti), sortiranje (po nazivu, ceni, datumu) i paginaciju. Rezultat se vraća zajedno sa metapodacima o stranicama, što omogućava efikasan prikaz velikog broja proizvoda. Filteri se prikazuju u bočnoj traci kataloga, a izabrani filteri se čuvaju u URL-u (pa su rezultati deljivi linkom).'));
body.push(p('Pretraga je neosetljiva na dijakritike: pri unosu se slova svode na osnovni oblik (č/ć→c, đ→dj, ž→z, š→s), pa npr. unos „suncane“ pronalazi „sunčane“, a „djir“ pronalazi „Đir“.'));
body.push(h2('5.6. Frontend'));
body.push(p('Frontend je razvijen u Angular-u (standalone komponente). Organizovan je u celine: katalog i detalji proizvoda, autentifikacija (prijava/registracija), korpa, plaćanje, porudžbine i administratorski panel. Za podatke je obezbeđena validacija formi, a komunikacija sa API-jem ide kroz HTTP servise. JWT token se automatski dodaje na zahteve kroz interceptor.'));
body.push(h2('5.7. Plaćanje (Stripe) i webhook'));
body.push(p('Nakon što kupac potvrdi korpu i unese adresu, backend kreira porudžbinu i Stripe Checkout sesiju, a korisnik se preusmerava na Stripe-ovu bezbednu stranicu za plaćanje karticom (test mode). Po izvršenoj uplati, Stripe šalje webhook obaveštenje (checkout.session.completed) backend-u, koji verifikuje potpis, umanjuje stanje na lageru, označava porudžbinu kao PLACENU i evidentira transakciju. Administrator u svom panelu vidi informacije o transakciji: koji proizvod je kupljen, po kojoj ceni, u kojoj količini i od strane kog kupca.'));
body.push(h2('5.8. Bezbednost'));
body.push(p('Lozinke se nikada ne čuvaju u čistom obliku (BCrypt heš). Ulazni podaci se validiraju i na klijentu i na serveru. Pristup operacijama je kontrolisan ulogama, a tajne (Stripe ključevi, konekcioni string) se drže izvan verzionisanog koda.'));

body.push(h2('5.9. Prikaz proizvoda — galerija i 360° prikaz'));
body.push(p('Svaki proizvod može imati više slika koje se na stranici detalja prikazuju kao galerija sa sličicama. Ukoliko proizvod poseduje set fotografija iz uglova, dostupan je i 360° prikaz u kojem se proizvod rotira prevlačenjem mišem ili prstom. Na stranici detalja prikazuju se i specifikacija (brend, oblik okvira, boja, vrsta stakla) i opis proizvoda.'));

body.push(h2('5.10. Obaveštenja o dostupnosti'));
body.push(p('Kada proizvod nije na stanju, prijavljeni kupac može kliknuti na „Obavesti me kada bude dostupno“ i tako zabeležiti interesovanje. Administrator u svom panelu vidi listu zainteresovanih kupaca po proizvodima (sa trenutnom dostupnošću) i može označiti zahtev kao obrađen.'));

body.push(h2('5.11. Izgled aplikacije'));
body.push(p('U nastavku su prikazani karakteristični ekrani aplikacije.'));
body.push(shot('katalog.png', 440));
body.push(caption('Slika 3: Katalog sa bočnim filterima i mrežom proizvoda'));
body.push(shot('detalji.png', 440));
body.push(caption('Slika 4: Stranica proizvoda (galerija / 360°, specifikacija i opis)'));
body.push(shot('prijava.png', 440));
body.push(caption('Slika 5: Prijava korisnika'));
body.push(shot('admin-proizvodi.png', 440));
body.push(caption('Slika 6: Administratorski panel — upravljanje proizvodima'));
body.push(shot('admin-transakcije.png', 440));
body.push(caption('Slika 7: Administratorski panel — pregled transakcija'));
body.push(shot('admin-obavestenja.png', 440));
body.push(caption('Slika 8: Administratorski panel — zahtevi za obaveštenja'));

// 6. Zaključak
body.push(h1('6. Zaključak'));
body.push(p('U okviru projekta razvijen je funkcionalan informacioni sistem za online prodaju naočara koji pokriva sve tražene segmente: UML modelovanje, relacionu bazu (code first), kompletan backend sa CRUD operacijama, autentifikacijom i autorizacijom, kao i frontend sa validacijom, pretragom, sortiranjem, paginacijom i integracijom Stripe plaćanja sa webhook detekcijom uplate.'));
body.push(p('Predloženo rešenje je praktično primenjivo i predstavlja osnovu koja se lako može proširiti — na primer mobilnom aplikacijom nad istim API-jem, sistemom preporuka ili virtuelnim isprobavanjem naočara. Realizacija projekta objedinjuje ključne oblasti razvoja modernih veb aplikacija i čini celovito razvojno iskustvo.'));

// ================= DOCUMENT =================
const doc = new Document({
  creator: 'Mina Rakić',
  title: 'Oko Sveta — Projektna dokumentacija',
  styles: {
    default: { document: { run: { font: 'Arial', size: 22 } } },
    paragraphStyles: [
      { id: 'Heading1', name: 'Heading 1', basedOn: 'Normal', next: 'Normal', quickFormat: true,
        run: { size: 30, bold: true, font: 'Arial', color: '0B5650' },
        paragraph: { spacing: { before: 280, after: 160 }, outlineLevel: 0 } },
      { id: 'Heading2', name: 'Heading 2', basedOn: 'Normal', next: 'Normal', quickFormat: true,
        run: { size: 25, bold: true, font: 'Arial', color: '0F766E' },
        paragraph: { spacing: { before: 200, after: 120 }, outlineLevel: 1 } },
    ]
  },
  numbering: { config: [
    { reference: 'b', levels: [{ level: 0, format: LevelFormat.BULLET, text: '•', alignment: AlignmentType.LEFT,
      style: { paragraph: { indent: { left: 720, hanging: 360 } } } }] }
  ] },
  sections: [{
    properties: { page: { size: { width: 11906, height: 16838 }, margin: { top: 1440, right: 1440, bottom: 1440, left: 1440 } } },
    footers: { default: new Footer({ children: [ new Paragraph({ alignment: AlignmentType.CENTER,
      children: [ new TextRun({ text: 'Oko Sveta — Projektna dokumentacija     ', size: 18, color: '888888' }),
        new TextRun({ children: [PageNumber.CURRENT], size: 18, color: '888888' }) ] }) ] }) },
    children: [...titleBlock, ...tocBlock, ...body]
  }]
});

Packer.toBuffer(doc).then(buf => { fs.writeFileSync(OUT, buf); console.log('OK ->', OUT); });
