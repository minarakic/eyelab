import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', redirectTo: 'katalog', pathMatch: 'full' },
  {
    path: 'katalog',
    loadComponent: () => import('./features/katalog/katalog').then(m => m.Katalog)
  },
  {
    path: 'prijava',
    loadComponent: () => import('./features/auth/prijava/prijava').then(m => m.Prijava)
  },
  {
    path: 'registracija',
    loadComponent: () => import('./features/auth/registracija/registracija').then(m => m.Registracija)
  },
  { path: '**', redirectTo: 'katalog' }
];
