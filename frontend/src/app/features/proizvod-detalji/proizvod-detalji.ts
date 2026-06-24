import { Component, OnInit, inject, signal } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { ProizvodiService } from '../../core/services/proizvodi.service';
import { KorpaService } from '../../core/services/korpa.service';
import { ObavestenjaService } from '../../core/services/obavestenja.service';
import { AuthService } from '../../core/services/auth.service';
import { porukaGreske } from '../../core/util/greske';
import { Proizvod } from '../../core/models/models';
import { ProductGallery } from '../../shared/product-gallery/product-gallery';

@Component({
  selector: 'app-proizvod-detalji',
  imports: [DecimalPipe, FormsModule, RouterLink, ProductGallery],
  templateUrl: './proizvod-detalji.html',
  styleUrl: './proizvod-detalji.scss'
})
export class ProizvodDetalji implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private proizvodiService = inject(ProizvodiService);
  private korpaService = inject(KorpaService);
  private obavestenjaService = inject(ObavestenjaService);
  protected auth = inject(AuthService);

  proizvod = signal<Proizvod | null>(null);
  ucitavanje = signal(true);
  kolicina = 1;
  poruka = signal<{ tip: 'uspeh' | 'greska'; tekst: string } | null>(null);

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.proizvodiService.jedan(id).subscribe({
      next: p => { this.proizvod.set(p); this.ucitavanje.set(false); },
      error: () => this.ucitavanje.set(false)
    });
  }

  /** Slike za galeriju: set slika ako postoji, inače glavna slika. */
  get slike(): string[] {
    const p = this.proizvod();
    if (!p) return [];
    if (p.slike && p.slike.length) return p.slike;
    return p.urlSlike ? [p.urlSlike] : [];
  }

  obavestiMe(): void {
    const p = this.proizvod();
    if (!p) return;
    if (!this.auth.jePrijavljen()) {
      this.router.navigate(['/prijava'], { queryParams: { povratak: `/proizvodi/${p.id}` } });
      return;
    }
    this.poruka.set(null);
    this.obavestenjaService.prijavi(p.id).subscribe({
      next: r => this.poruka.set({ tip: 'uspeh', tekst: r.poruka }),
      error: (e: HttpErrorResponse) =>
        this.poruka.set({ tip: 'greska', tekst: porukaGreske(e, 'Greška pri prijavi za obaveštenje.') })
    });
  }

  dodajUKorpu(): void {
    const p = this.proizvod();
    if (!p) return;
    if (!this.auth.jePrijavljen()) {
      this.router.navigate(['/prijava'], { queryParams: { povratak: `/proizvodi/${p.id}` } });
      return;
    }
    this.poruka.set(null);
    this.korpaService.dodaj(p.id, this.kolicina).subscribe({
      next: () => this.poruka.set({ tip: 'uspeh', tekst: 'Proizvod je dodat u korpu.' }),
      error: (e: HttpErrorResponse) =>
        this.poruka.set({ tip: 'greska', tekst: porukaGreske(e, 'Greška pri dodavanju u korpu.') })
    });
  }
}
