import { Component, OnInit, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { KorpaService } from '../../../core/services/korpa.service';

@Component({
  selector: 'app-placanje-uspeh',
  imports: [RouterLink],
  templateUrl: './uspeh.html',
  styleUrl: './uspeh.scss'
})
export class PlacanjeUspeh implements OnInit {
  private korpaService = inject(KorpaService);

  ngOnInit(): void {
    // Korpa je ispražnjena na serveru (webhook); osveži lokalno stanje
    this.korpaService.ucitaj();
  }
}
