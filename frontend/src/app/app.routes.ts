import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', redirectTo: 'katalog', pathMatch: 'full' },
  {
    path: 'katalog',
    loadComponent: () => import('./features/katalog/katalog').then(m => m.Katalog)
  },
  { path: '**', redirectTo: 'katalog' }
];
