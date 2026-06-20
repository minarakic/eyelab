import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DecimalPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ProizvodiService } from '../../../core/services/proizvodi.service';
import { KategorijeService } from '../../../core/services/kategorije.service';
import { Kategorija, Proizvod, SacuvajProizvod } from '../../../core/models/models';
import { porukaGreske } from '../../../core/util/greske';

@Component({
  selector: 'app-admin-proizvodi',
  imports: [FormsModule, DecimalPipe],
  templateUrl: './admin-proizvodi.html',
  styleUrl: './admin-proizvodi.scss'
})
export class AdminProizvodi implements OnInit {
  private service = inject(ProizvodiService);
  private kategorijeService = inject(KategorijeService);

  proizvodi = signal<Proizvod[]>([]);
  kategorije = signal<Kategorija[]>([]);
  greska = signal<string | null>(null);

  uredjivanjeId: number | null = null;
  model: SacuvajProizvod = this.prazanModel();
  slikeText = '';

  ngOnInit(): void {
    this.kategorijeService.sve().subscribe(k => this.kategorije.set(k));
    this.ucitaj();
  }

  private prazanModel(): SacuvajProizvod {
    return {
      naziv: '', opis: '', cena: 0, kolicinaNaStanju: 0, dostupan: true, urlSlike: '',
      kategorijaId: undefined, brend: '', oblikOkvira: '', boja: '', vrstaStakla: ''
    };
  }

  ucitaj(): void {
    this.service.lista({ velicinaStrane: 100, sortBy: 'naziv' })
      .subscribe(r => this.proizvodi.set(r.stavke));
  }

  novi(): void {
    this.uredjivanjeId = null;
    this.model = this.prazanModel();
    this.slikeText = '';
    this.greska.set(null);
  }

  uredi(p: Proizvod): void {
    this.uredjivanjeId = p.id;
    this.model = {
      naziv: p.naziv, opis: p.opis, cena: p.cena, kolicinaNaStanju: p.kolicinaNaStanju,
      dostupan: p.dostupan, urlSlike: p.urlSlike, kategorijaId: p.kategorijaId,
      brend: p.brend, oblikOkvira: p.oblikOkvira, boja: p.boja, vrstaStakla: p.vrstaStakla
    };
    this.slikeText = (p.slike ?? []).join('\n');
    this.greska.set(null);
  }

  sacuvaj(): void {
    if (!this.model.naziv?.trim()) { this.greska.set('Naziv je obavezan.'); return; }
    if (!this.model.opis?.trim()) { this.greska.set('Opis je obavezan.'); return; }
    if (!this.model.kategorijaId) { this.greska.set('Izaberite kategoriju.'); return; }
    this.greska.set(null);

    const payload: SacuvajProizvod = {
      ...this.model,
      slikeUrls: this.slikeText.split(/\r?\n/).map(s => s.trim()).filter(s => s.length > 0)
    };
    const akcija: Observable<unknown> = this.uredjivanjeId
      ? this.service.izmeni(this.uredjivanjeId, payload)
      : this.service.kreiraj(payload);
    akcija.subscribe({
      next: () => { this.novi(); this.ucitaj(); },
      error: (e: HttpErrorResponse) => this.greska.set(porukaGreske(e, 'Greška pri čuvanju.'))
    });
  }

  obrisi(p: Proizvod): void {
    if (!confirm(`Obrisati proizvod „${p.naziv}“?`)) return;
    this.service.obrisi(p.id).subscribe({
      next: () => this.ucitaj(),
      error: (e: HttpErrorResponse) => this.greska.set(porukaGreske(e, 'Greška pri brisanju.'))
    });
  }
}
