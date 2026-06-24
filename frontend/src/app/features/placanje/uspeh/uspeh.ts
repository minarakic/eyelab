import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { KorpaService } from '../../../core/services/korpa.service';
import { PlacanjeService } from '../../../core/services/placanje.service';

@Component({
  selector: 'app-placanje-uspeh',
  imports: [RouterLink],
  templateUrl: './uspeh.html',
  styleUrl: './uspeh.scss'
})
export class PlacanjeUspeh implements OnInit {
  private korpaService = inject(KorpaService);
  private placanjeService = inject(PlacanjeService);
  private route = inject(ActivatedRoute);

  potvrdjeno = signal<boolean | null>(null); // null = u toku

  ngOnInit(): void {
    const sessionId = this.route.snapshot.queryParamMap.get('session_id');
    if (sessionId) {
      // Potvrdi uplatu na serveru (radi i bez webhook-a) pa osveži korpu
      this.placanjeService.potvrdi(sessionId).subscribe({
        next: r => { this.potvrdjeno.set(r.placeno); this.korpaService.ucitaj(); },
        error: () => { this.potvrdjeno.set(false); this.korpaService.ucitaj(); }
      });
    } else {
      this.potvrdjeno.set(true);
      this.korpaService.ucitaj();
    }
  }
}
