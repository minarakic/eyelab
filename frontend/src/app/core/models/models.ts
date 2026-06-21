// Modeli koji odgovaraju DTO-ovima sa backend-a

export type Uloga = 'ADMIN' | 'CUSTOMER';
export type StatusPorudzbine = 'KREIRANA' | 'PLACENA' | 'POSLATA' | 'ISPORUCENA' | 'OTKAZANA';
export type StatusTransakcije = 'NA_CEKANJU' | 'USPESNA' | 'NEUSPESNA';

export interface AuthOdgovor {
  korisnikId: number;
  token: string;
  istekTokena: string;
  email: string;
  ime: string;
  prezime: string;
  uloga: Uloga;
}

export interface StranicniRezultat<T> {
  stavke: T[];
  ukupnoStavki: number;
  strana: number;
  velicinaStrane: number;
  ukupnoStrana: number;
}

export interface Kategorija {
  id: number;
  naziv: string;
  opis?: string;
  urlSlike?: string;
  brojProizvoda?: number;
}

export interface Proizvod {
  id: number;
  naziv: string;
  opis?: string;
  cena: number;
  kolicinaNaStanju: number;
  dostupan: boolean;
  urlSlike?: string;
  datumKreiranja: string;
  kategorijaId: number;
  kategorijaNaziv?: string;
  brend?: string;
  oblikOkvira?: string;
  boja?: string;
  vrstaStakla?: string;
  slike?: string[];
}

/** Payload za čuvanje proizvoda (uključuje slikeUrls koji backend očekuje). */
export interface SacuvajProizvod extends Partial<Proizvod> {
  slikeUrls?: string[];
}

export interface ProizvodFilter {
  pojam?: string;
  kategorijaId?: number;
  brend?: string;
  oblikOkvira?: string;
  boja?: string;
  vrstaStakla?: string;
  minCena?: number;
  maxCena?: number;
  samoDostupni?: boolean;
  sortBy?: 'naziv' | 'cena' | 'datum';
  sortOpadajuce?: boolean;
  strana?: number;
  velicinaStrane?: number;
}

export interface StavkaKorpe {
  id: number;
  proizvodId: number;
  nazivProizvoda: string;
  cena: number;
  kolicina: number;
  urlSlike?: string;
  kolicinaNaStanju: number;
  ukupnaCenaStavke: number;
}

export interface Korpa {
  stavke: StavkaKorpe[];
  ukupnoStavki: number;
  ukupnaCena: number;
}

export interface StavkaPorudzbine {
  proizvodId: number;
  nazivProizvoda: string;
  kolicina: number;
  jedinicnaCena: number;
  ukupnaCena: number;
}

export interface Porudzbina {
  id: number;
  datumKreiranja: string;
  status: StatusPorudzbine;
  ukupnaCena: number;
  adresaDostave: string;
  korisnikId: number;
  korisnikEmail?: string;
  stavke: StavkaPorudzbine[];
}

export interface TransakcijaStavka {
  proizvodId: number;
  nazivProizvoda: string;
  kolicina: number;
  jedinicnaCena: number;
  ukupnaCena: number;
}

export interface Transakcija {
  id: number;
  porudzbinaId: number;
  iznos: number;
  valuta: string;
  status: StatusTransakcije;
  stripePaymentId?: string;
  webhookVerifikovan: boolean;
  datumPlacanja: string;
  korisnikId: number;
  korisnikEmail: string;
  kupacImePrezime: string;
  stavke: TransakcijaStavka[];
}

export interface Obavestenje {
  id: number;
  proizvodId: number;
  nazivProizvoda: string;
  kolicinaNaStanju: number;
  proizvodDostupan: boolean;
  kupacImePrezime: string;
  korisnikEmail: string;
  datumZahteva: string;
  obradjeno: boolean;
}

export interface Korisnik {
  id: number;
  ime: string;
  prezime: string;
  email: string;
  telefon?: string;
  adresa?: string;
  uloga: Uloga;
  aktivan: boolean;
  datumRegistracije: string;
}
