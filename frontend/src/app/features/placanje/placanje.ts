import { Component, OnInit, inject, signal } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { KorpaService } from '../../core/services/korpa.service';
import { PlacanjeService } from '../../core/services/placanje.service';

@Component({
  selector: 'app-placanje',
  imports: [DecimalPipe, FormsModule, RouterLink],
  templateUrl: './placanje.html',
  styleUrl: './placanje.scss'
})
export class Placanje implements OnInit {
  protected korpaService = inject(KorpaService);
  private placanjeService = inject(PlacanjeService);
  private router = inject(Router);

  adresaDostave = '';
  greska = signal<string | null>(null);
  slanje = signal(false);

  ngOnInit(): void {
    this.korpaService.ucitaj();
  }

  plati(): void {
    if (!this.adresaDostave.trim()) {
      this.greska.set('Unesite adresu dostave.');
      return;
    }
    this.slanje.set(true);
    this.greska.set(null);
    this.placanjeService.checkout(this.adresaDostave).subscribe({
      next: r => { window.location.href = r.url; },  // preusmeravanje na Stripe Checkout
      error: (e: HttpErrorResponse) => {
        this.greska.set(e.error?.poruka ?? 'Greška pri pokretanju plaćanja.');
        this.slanje.set(false);
      }
    });
  }
}
