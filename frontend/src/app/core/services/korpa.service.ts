import { HttpClient } from '@angular/common/http';
import { Injectable, computed, effect, inject, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Korpa } from '../models/models';
import { AuthService } from './auth.service';

@Injectable({ providedIn: 'root' })
export class KorpaService {
  private http = inject(HttpClient);
  private auth = inject(AuthService);
  private base = `${environment.apiUrl}/korpa`;

  korpa = signal<Korpa | null>(null);
  brojStavki = computed(() => this.korpa()?.ukupnoStavki ?? 0);

  constructor() {
    // Korpa se sinhronizuje sa stanjem prijave
    effect(() => {
      if (this.auth.jePrijavljen()) {
        this.ucitaj();
      } else {
        this.korpa.set(null);
      }
    });
  }

  ucitaj(): void {
    this.http.get<Korpa>(this.base).subscribe({
      next: k => this.korpa.set(k),
      error: () => this.korpa.set(null)
    });
  }

  dodaj(proizvodId: number, kolicina: number): Observable<Korpa> {
    return this.http.post<Korpa>(this.base, { proizvodId, kolicina })
      .pipe(tap(k => this.korpa.set(k)));
  }

  izmeniKolicinu(id: number, kolicina: number): Observable<Korpa> {
    return this.http.put<Korpa>(`${this.base}/${id}`, { kolicina })
      .pipe(tap(k => this.korpa.set(k)));
  }

  ukloni(id: number): Observable<Korpa> {
    return this.http.delete<Korpa>(`${this.base}/${id}`)
      .pipe(tap(k => this.korpa.set(k)));
  }

  isprazni(): Observable<void> {
    return this.http.delete<void>(this.base)
      .pipe(tap(() => this.korpa.set({ stavke: [], ukupnoStavki: 0, ukupnaCena: 0 })));
  }
}
