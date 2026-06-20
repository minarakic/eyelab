import { HttpErrorResponse } from '@angular/common/http';

/**
 * Izvlači čitljivu poruku iz HTTP greške:
 * - { poruka } (naš API),
 * - { errors: {...} } (ASP.NET validacija),
 * - status 0 (server nedostupan).
 */
export function porukaGreske(e: HttpErrorResponse, podrazumevana = 'Došlo je do greške. Pokušajte ponovo.'): string {
  const err = e?.error;
  if (typeof err === 'string' && err.trim()) return err;
  if (err?.poruka) return err.poruka;
  if (err?.errors && typeof err.errors === 'object') {
    const prve = Object.values(err.errors)[0];
    if (Array.isArray(prve) && prve.length) return String(prve[0]);
  }
  if (err?.title) return err.title;
  if (e?.status === 0) return 'Server nije dostupan. Proverite da li je backend pokrenut.';
  return podrazumevana;
}
