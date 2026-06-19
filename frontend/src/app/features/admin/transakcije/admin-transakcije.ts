import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe, DecimalPipe } from '@angular/common';
import { TransakcijeService } from '../../../core/services/transakcije.service';
import { Transakcija } from '../../../core/models/models';

@Component({
  selector: 'app-admin-transakcije',
  imports: [DecimalPipe, DatePipe],
  templateUrl: './admin-transakcije.html',
  styleUrl: './admin-transakcije.scss'
})
export class AdminTransakcije implements OnInit {
  private service = inject(TransakcijeService);
  transakcije = signal<Transakcija[]>([]);
  ucitavanje = signal(true);

  ngOnInit(): void {
    this.service.sve().subscribe({
      next: t => { this.transakcije.set(t); this.ucitavanje.set(false); },
      error: () => this.ucitavanje.set(false)
    });
  }
}
