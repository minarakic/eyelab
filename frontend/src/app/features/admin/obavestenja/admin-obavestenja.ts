import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { ObavestenjaService } from '../../../core/services/obavestenja.service';
import { Obavestenje } from '../../../core/models/models';

@Component({
  selector: 'app-admin-obavestenja',
  imports: [DatePipe],
  templateUrl: './admin-obavestenja.html',
  styleUrl: './admin-obavestenja.scss'
})
export class AdminObavestenja implements OnInit {
  private service = inject(ObavestenjaService);
  obavestenja = signal<Obavestenje[]>([]);
  ucitavanje = signal(true);

  ngOnInit(): void { this.ucitaj(); }

  ucitaj(): void {
    this.service.sve().subscribe({
      next: o => { this.obavestenja.set(o); this.ucitavanje.set(false); },
      error: () => this.ucitavanje.set(false)
    });
  }

  oznaciObradjeno(o: Obavestenje): void {
    this.service.obradjeno(o.id).subscribe(() => this.ucitaj());
  }

  obrisi(o: Obavestenje): void {
    if (!confirm('Obrisati ovaj zahtev?')) return;
    this.service.obrisi(o.id).subscribe(() => this.ucitaj());
  }
}
