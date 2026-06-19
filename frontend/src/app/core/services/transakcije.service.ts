import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { StatusTransakcije, Transakcija } from '../models/models';

@Injectable({ providedIn: 'root' })
export class TransakcijeService {
  private http = inject(HttpClient);
  private base = `${environment.apiUrl}/transakcije`;

  sve(status?: StatusTransakcije): Observable<Transakcija[]> {
    let params = new HttpParams();
    if (status) params = params.set('status', status);
    return this.http.get<Transakcija[]>(this.base, { params });
  }
}
