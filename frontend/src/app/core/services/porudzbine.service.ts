import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Porudzbina, StatusPorudzbine } from '../models/models';

@Injectable({ providedIn: 'root' })
export class PorudzbineService {
  private http = inject(HttpClient);
  private base = `${environment.apiUrl}/porudzbine`;

  moje(): Observable<Porudzbina[]> {
    return this.http.get<Porudzbina[]>(`${this.base}/moje`);
  }

  sve(status?: StatusPorudzbine): Observable<Porudzbina[]> {
    let params = new HttpParams();
    if (status) params = params.set('status', status);
    return this.http.get<Porudzbina[]>(this.base, { params });
  }

  jedna(id: number): Observable<Porudzbina> {
    return this.http.get<Porudzbina>(`${this.base}/${id}`);
  }

  izmeniStatus(id: number, status: StatusPorudzbine): Observable<Porudzbina> {
    return this.http.put<Porudzbina>(`${this.base}/${id}/status`, { status });
  }
}
