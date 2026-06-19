import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth-guard';

export const routes: Routes = [
  { path: '', redirectTo: 'katalog', pathMatch: 'full' },
  {
    path: 'katalog',
    loadComponent: () => import('./features/katalog/katalog').then(m => m.Katalog)
  },
  {
    path: 'proizvodi/:id',
    loadComponent: () => import('./features/proizvod-detalji/proizvod-detalji').then(m => m.ProizvodDetalji)
  },
  {
    path: 'korpa',
    canActivate: [authGuard],
    loadComponent: () => import('./features/korpa/korpa').then(m => m.KorpaStranica)
  },
  {
    path: 'placanje',
    canActivate: [authGuard],
    loadComponent: () => import('./features/placanje/placanje').then(m => m.Placanje)
  },
  {
    path: 'placanje/uspeh',
    canActivate: [authGuard],
    loadComponent: () => import('./features/placanje/uspeh/uspeh').then(m => m.PlacanjeUspeh)
  },
  {
    path: 'placanje/otkazano',
    canActivate: [authGuard],
    loadComponent: () => import('./features/placanje/otkazano/otkazano').then(m => m.PlacanjeOtkazano)
  },
  {
    path: 'porudzbine',
    canActivate: [authGuard],
    loadComponent: () => import('./features/porudzbine/moje-porudzbine').then(m => m.MojePorudzbine)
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
