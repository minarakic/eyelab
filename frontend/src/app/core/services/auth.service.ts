import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthOdgovor } from '../models/models';

interface PrijavaZahtev { email: string; lozinka: string; }
interface RegistracijaZahtev {
  ime: string; prezime: string; email: string; lozinka: string;
  telefon?: string; adresa?: string;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);
  private base = `${environment.apiUrl}/auth`;
  private kljuc = 'eonis_auth';

  trenutniKorisnik = signal<AuthOdgovor | null>(this.ucitajIzMemorije());
  jePrijavljen = computed(() => this.trenutniKorisnik() !== null);
  jeAdmin = computed(() => this.trenutniKorisnik()?.uloga === 'ADMIN');

  prijava(dto: PrijavaZahtev): Observable<AuthOdgovor> {
    return this.http.post<AuthOdgovor>(`${this.base}/prijava`, dto)
      .pipe(tap(r => this.sacuvaj(r)));
  }

  registracija(dto: RegistracijaZahtev): Observable<AuthOdgovor> {
    return this.http.post<AuthOdgovor>(`${this.base}/registracija`, dto)
      .pipe(tap(r => this.sacuvaj(r)));
  }

  odjava(): void {
    localStorage.removeItem(this.kljuc);
    this.trenutniKorisnik.set(null);
    this.router.navigate(['/prijava']);
  }

  token(): string | null {
    return this.trenutniKorisnik()?.token ?? null;
  }

  private sacuvaj(r: AuthOdgovor): void {
    localStorage.setItem(this.kljuc, JSON.stringify(r));
    this.trenutniKorisnik.set(r);
  }

  private ucitajIzMemorije(): AuthOdgovor | null {
    const raw = localStorage.getItem(this.kljuc);
    if (!raw) return null;
    try {
      const r = JSON.parse(raw) as AuthOdgovor;
      // Ako je token istekao, smatramo da korisnik nije prijavljen
      if (r.istekTokena && new Date(r.istekTokena) < new Date()) {
        localStorage.removeItem(this.kljuc);
        return null;
      }
      return r;
    } catch {
      return null;
    }
  }
}
