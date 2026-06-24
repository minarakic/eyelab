import { Component, OnInit, inject, signal } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { RouterLink, Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { KorpaService } from '../../core/services/korpa.service';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-korpa',
  imports: [DecimalPipe, RouterLink],
  templateUrl: './korpa.html',
  styleUrl: './korpa.scss'
})
export class KorpaStranica implements OnInit {
  protected korpaService = inject(KorpaService);
  private auth = inject(AuthService);
  private router = inject(Router);
  greska = signal<string | null>(null);

  ngOnInit(): void {
    // Admini ne smeju pristupiti korpi – preusmeravamo na početnu stranicu.
    if (this.auth.jeAdmin()) {
      this.router.navigateByUrl('/');
      return;
    }
    this.korpaService.ucitaj();
  }

  promeniKolicinu(id: number, kolicina: number): void {
    if (kolicina < 1) return;
    this.greska.set(null);
    this.korpaService.izmeniKolicinu(id, kolicina).subscribe({
      error: (e: HttpErrorResponse) => this.greska.set(e.error?.poruka ?? 'Greška pri izmeni količine.')
    });
  }

  ukloni(id: number): void {
    this.korpaService.ukloni(id).subscribe();
  }

  isprazni(): void {
    this.korpaService.isprazni().subscribe();
  }
}
