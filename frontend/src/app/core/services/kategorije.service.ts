import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Kategorija } from '../models/models';

@Injectable({ providedIn: 'root' })
export class KategorijeService {
  private http = inject(HttpClient);
  private base = `${environment.apiUrl}/kategorije`;

  sve(): Observable<Kategorija[]> {
    return this.http.get<Kategorija[]>(this.base);
  }

  jedna(id: number): Observable<Kategorija> {
    return this.http.get<Kategorija>(`${this.base}/${id}`);
  }

  kreiraj(dto: Partial<Kategorija>): Observable<Kategorija> {
    return this.http.post<Kategorija>(this.base, dto);
  }

  izmeni(id: number, dto: Partial<Kategorija>): Observable<void> {
    return this.http.put<void>(`${this.base}/${id}`, dto);
  }

  obrisi(id: number): Observable<void> {
    return this.http.delete<void>(`${this.base}/${id}`);
  }
}
