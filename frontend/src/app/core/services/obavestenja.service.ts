import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Obavestenje } from '../models/models';

@Injectable({ providedIn: 'root' })
export class ObavestenjaService {
  private http = inject(HttpClient);
  private base = `${environment.apiUrl}/obavestenja`;

  prijavi(proizvodId: number): Observable<{ poruka: string }> {
    return this.http.post<{ poruka: string }>(this.base, { proizvodId });
  }

  sve(samoNeobradjena?: boolean): Observable<Obavestenje[]> {
    let params = new HttpParams();
    if (samoNeobradjena) params = params.set('samoNeobradjena', true);
    return this.http.get<Obavestenje[]>(this.base, { params });
  }

  obradjeno(id: number): Observable<void> {
    return this.http.put<void>(`${this.base}/${id}/obradjeno`, {});
  }

  obrisi(id: number): Observable<void> {
    return this.http.delete<void>(`${this.base}/${id}`);
  }
}
