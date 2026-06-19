import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DecimalPipe } from '@angular/common';
import { ProizvodiService } from '../../core/services/proizvodi.service';
import { KategorijeService } from '../../core/services/kategorije.service';
import { Kategorija, Proizvod, ProizvodFilter, StranicniRezultat } from '../../core/models/models';

@Component({
  selector: 'app-katalog',
  imports: [FormsModule, DecimalPipe],
  templateUrl: './katalog.html',
  styleUrl: './katalog.scss'
})
export class Katalog implements OnInit {
  private proizvodiService = inject(ProizvodiService);
  private kategorijeService = inject(KategorijeService);

  rezultat = signal<StranicniRezultat<Proizvod> | null>(null);
  kategorije = signal<Kategorija[]>([]);
  ucitavanje = signal(false);

  // Stanje filtera
  pojam = '';
  kategorijaId: number | null = null;
  sort = 'naziv:false'; // vrednost: "polje:opadajuce"
  strana = 1;
  velicinaStrane = 6;

  ngOnInit(): void {
    this.kategorijeService.sve().subscribe(k => this.kategorije.set(k));
    this.ucitaj();
  }

  ucitaj(): void {
    this.ucitavanje.set(true);
    const [sortBy, opad] = this.sort.split(':');
    const filter: ProizvodFilter = {
      pojam: this.pojam || undefined,
      kategorijaId: this.kategorijaId ?? undefined,
      sortBy: sortBy as ProizvodFilter['sortBy'],
      sortOpadajuce: opad === 'true',
      strana: this.strana,
      velicinaStrane: this.velicinaStrane
    };
    this.proizvodiService.lista(filter).subscribe({
      next: r => { this.rezultat.set(r); this.ucitavanje.set(false); },
      error: () => this.ucitavanje.set(false)
    });
  }

  primeniFiltere(): void {
    this.strana = 1;
    this.ucitaj();
  }

  idiNaStranu(s: number): void {
    const r = this.rezultat();
    if (!r || s < 1 || s > r.ukupnoStrana) return;
    this.strana = s;
    this.ucitaj();
  }

  resetuj(): void {
    this.pojam = '';
    this.kategorijaId = null;
    this.sort = 'naziv:false';
    this.strana = 1;
    this.ucitaj();
  }

  get straneArray(): number[] {
    const r = this.rezultat();
    return r ? Array.from({ length: r.ukupnoStrana }, (_, i) => i + 1) : [];
  }
}
