import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Proizvod, ProizvodFilter, StranicniRezultat } from '../models/models';

@Injectable({ providedIn: 'root' })
export class ProizvodiService {
  private http = inject(HttpClient);
  private base = `${environment.apiUrl}/proizvodi`;

  lista(filter: ProizvodFilter): Observable<StranicniRezultat<Proizvod>> {
    let params = new HttpParams();
    if (filter.pojam) params = params.set('pojam', filter.pojam);
    if (filter.kategorijaId != null) params = params.set('kategorijaId', filter.kategorijaId);
    if (filter.minCena != null) params = params.set('minCena', filter.minCena);
    if (filter.maxCena != null) params = params.set('maxCena', filter.maxCena);
    if (filter.samoDostupni != null) params = params.set('samoDostupni', filter.samoDostupni);
    if (filter.sortBy) params = params.set('sortBy', filter.sortBy);
    if (filter.sortOpadajuce != null) params = params.set('sortOpadajuce', filter.sortOpadajuce);
    if (filter.strana != null) params = params.set('strana', filter.strana);
    if (filter.velicinaStrane != null) params = params.set('velicinaStrane', filter.velicinaStrane);
    return this.http.get<StranicniRezultat<Proizvod>>(this.base, { params });
  }

  jedan(id: number): Observable<Proizvod> {
    return this.http.get<Proizvod>(`${this.base}/${id}`);
  }

  kreiraj(dto: Partial<Proizvod>): Observable<Proizvod> {
    return this.http.post<Proizvod>(this.base, dto);
  }

  izmeni(id: number, dto: Partial<Proizvod>): Observable<void> {
    return this.http.put<void>(`${this.base}/${id}`, dto);
  }

  obrisi(id: number): Observable<void> {
    return this.http.delete<void>(`${this.base}/${id}`);
  }
}
