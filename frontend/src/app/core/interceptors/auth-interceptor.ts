import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';

/**
 * Dodaje JWT token na svaki zahtev. Ako autentifikovan zahtev vrati 401
 * (npr. istekao token), automatski odjavljuje korisnika.
 */
export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  const token = auth.token();

  if (token) {
    req = req.clone({ setHeaders: { Authorization: `Bearer ${token}` } });
  }

  return next(req).pipe(
    catchError(err => {
      if (err.status === 401 && token) {
        auth.odjava();
      }
      return throwError(() => err);
    })
  );
};
