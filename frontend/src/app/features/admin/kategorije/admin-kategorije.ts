import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { Observable } from 'rxjs';
import { KategorijeService } from '../../../core/services/kategorije.service';
import { Kategorija } from '../../../core/models/models';

@Component({
  selector: 'app-admin-kategorije',
  imports: [FormsModule],
  templateUrl: './admin-kategorije.html',
  styleUrl: './admin-kategorije.scss'
})
export class AdminKategorije implements OnInit {
  private service = inject(KategorijeService);

  kategorije = signal<Kategorija[]>([]);
  greska = signal<string | null>(null);

  // Forma
  uredjivanjeId: number | null = null;
  model: Partial<Kategorija> = { naziv: '', opis: '', urlSlike: '' };

  ngOnInit(): void { this.ucitaj(); }

  ucitaj(): void {
    this.service.sve().subscribe(k => this.kategorije.set(k));
  }

  novi(): void {
    this.uredjivanjeId = null;
    this.model = { naziv: '', opis: '', urlSlike: '' };
    this.greska.set(null);
  }

  uredi(k: Kategorija): void {
    this.uredjivanjeId = k.id;
    this.model = { naziv: k.naziv, opis: k.opis, urlSlike: k.urlSlike };
    this.greska.set(null);
  }

  sacuvaj(): void {
    if (!this.model.naziv?.trim()) { this.greska.set('Naziv je obavezan.'); return; }
    this.greska.set(null);
    const akcija: Observable<unknown> = this.uredjivanjeId
      ? this.service.izmeni(this.uredjivanjeId, this.model)
      : this.service.kreiraj(this.model);
    akcija.subscribe({
      next: () => { this.novi(); this.ucitaj(); },
      error: (e: HttpErrorResponse) => this.greska.set(e.error?.poruka ?? 'Greška pri čuvanju.')
    });
  }

  obrisi(k: Kategorija): void {
    if (!confirm(`Obrisati kategoriju „${k.naziv}“?`)) return;
    this.service.obrisi(k.id).subscribe({
      next: () => this.ucitaj(),
      error: (e: HttpErrorResponse) => this.greska.set(e.error?.poruka ?? 'Greška pri brisanju.')
    });
  }
}
