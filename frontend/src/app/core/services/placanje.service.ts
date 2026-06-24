import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface CheckoutOdgovor {
  url: string;
  porudzbinaId: number;
}

@Injectable({ providedIn: 'root' })
export class PlacanjeService {
  private http = inject(HttpClient);
  private base = `${environment.apiUrl}/placanje`;

  checkout(adresaDostave: string): Observable<CheckoutOdgovor> {
    return this.http.post<CheckoutOdgovor>(`${this.base}/checkout`, { adresaDostave });
  }

  /** Potvrđuje plaćanje sa Stripe-a po povratku na stranicu „uspeh". */
  potvrdi(sessionId: string): Observable<{ placeno: boolean }> {
    return this.http.post<{ placeno: boolean }>(`${this.base}/potvrdi/${sessionId}`, {});
  }
}
