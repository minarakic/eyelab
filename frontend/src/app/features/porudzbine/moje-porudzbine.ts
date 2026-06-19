import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe, DecimalPipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { PorudzbineService } from '../../core/services/porudzbine.service';
import { Porudzbina } from '../../core/models/models';

@Component({
  selector: 'app-moje-porudzbine',
  imports: [DecimalPipe, DatePipe, RouterLink],
  templateUrl: './moje-porudzbine.html',
  styleUrl: './moje-porudzbine.scss'
})
export class MojePorudzbine implements OnInit {
  private porudzbineService = inject(PorudzbineService);
  porudzbine = signal<Porudzbina[]>([]);
  ucitavanje = signal(true);

  ngOnInit(): void {
    this.porudzbineService.moje().subscribe({
      next: p => { this.porudzbine.set(p); this.ucitavanje.set(false); },
      error: () => this.ucitavanje.set(false)
    });
  }
}
