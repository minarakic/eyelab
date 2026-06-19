import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe, DecimalPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { PorudzbineService } from '../../../core/services/porudzbine.service';
import { Porudzbina, StatusPorudzbine } from '../../../core/models/models';

@Component({
  selector: 'app-admin-porudzbine',
  imports: [DecimalPipe, DatePipe, FormsModule],
  templateUrl: './admin-porudzbine.html',
  styleUrl: './admin-porudzbine.scss'
})
export class AdminPorudzbine implements OnInit {
  private service = inject(PorudzbineService);

  porudzbine = signal<Porudzbina[]>([]);
  greska = signal<string | null>(null);
  filterStatus: StatusPorudzbine | '' = '';

  statusi: StatusPorudzbine[] = ['KREIRANA', 'PLACENA', 'POSLATA', 'ISPORUCENA', 'OTKAZANA'];

  ngOnInit(): void { this.ucitaj(); }

  ucitaj(): void {
    this.service.sve(this.filterStatus || undefined).subscribe(p => this.porudzbine.set(p));
  }

  promeniStatus(p: Porudzbina, status: StatusPorudzbine): void {
    this.greska.set(null);
    this.service.izmeniStatus(p.id, status).subscribe({
      next: azurirana => {
        this.porudzbine.update(lista => lista.map(x => x.id === p.id ? azurirana : x));
      },
      error: (e: HttpErrorResponse) => this.greska.set(e.error?.poruka ?? 'Greška pri izmeni statusa.')
    });
  }
}
