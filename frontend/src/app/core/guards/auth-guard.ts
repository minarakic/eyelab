import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

/** Dozvoljava pristup samo prijavljenim korisnicima. */
export const authGuard: CanActivateFn = (route, state) => {
  const auth = inject(AuthService);
  const router = inject(Router);
  if (auth.jePrijavljen()) return true;
  router.navigate(['/prijava'], { queryParams: { povratak: state.url } });
  return false;
};

/** Dozvoljava pristup samo administratorima (RBAC). */
export const adminGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);
  if (auth.jeAdmin()) return true;
  router.navigate(['/']);
  return false;
};
