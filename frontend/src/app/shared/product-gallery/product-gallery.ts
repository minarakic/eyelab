import { Component, computed, effect, input, signal } from '@angular/core';

/**
 * ProductGallery — slider slika proizvoda.
 * Animacija preko CSS `transform: translate3d(...)`:
 *   aktivna → translateX(0), sledeća → translateX(100%), prethodna → translateX(-100%).
 * Tranzicija: transform 400ms ease-out, opacity 800ms ease-in-out.
 * Navigacija: strelice levo/desno i klik na thumbnail.
 */
@Component({
  selector: 'app-product-gallery',
  imports: [],
  templateUrl: './product-gallery.html',
  styleUrl: './product-gallery.scss'
})
export class ProductGallery {
  /** Lista URL-ova slika. */
  slike = input<string[]>([]);

  /** Indeks trenutno aktivne slike. */
  aktivni = signal(0);

  brojSlika = computed(() => this.slike().length);

  constructor() {
    // Pri promeni ulazne liste, vrati prikaz na prvu sliku
    effect(() => { this.slike(); this.aktivni.set(0); });
  }

  izaberi(i: number): void {
    if (i >= 0 && i < this.brojSlika()) this.aktivni.set(i);
  }

  prethodna(): void {
    const n = this.brojSlika();
    if (n) this.aktivni.set((this.aktivni() - 1 + n) % n);
  }

  sledeca(): void {
    const n = this.brojSlika();
    if (n) this.aktivni.set((this.aktivni() + 1) % n);
  }

  /** Klasa slajda u zavisnosti od pozicije u odnosu na aktivnu (kružno). */
  klasa(i: number): string {
    const a = this.aktivni();
    const n = this.brojSlika();
    if (i === a) return 'aktivna';
    if (i === (a - 1 + n) % n) return 'prethodna';
    if (i === (a + 1) % n) return 'sledeca';
    return 'skriveno';
  }
}
