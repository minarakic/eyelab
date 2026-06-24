import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DecimalPipe } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { FilterOpcije, ProizvodiService } from '../../core/services/proizvodi.service';
import { KategorijeService } from '../../core/services/kategorije.service';
import { KorpaService } from '../../core/services/korpa.service';
import { AuthService } from '../../core/services/auth.service';
import { porukaGreske } from '../../core/util/greske';
import { Kategorija, Proizvod, ProizvodFilter, StranicniRezultat } from '../../core/models/models';

@Component({
  selector: 'app-katalog',
  imports: [FormsModule, DecimalPipe, RouterLink],
  templateUrl: './katalog.html',
  styleUrl: './katalog.scss'
})
export class Katalog implements OnInit {
  private proizvodiService = inject(ProizvodiService);
  private kategorijeService = inject(KategorijeService);
  private korpaService = inject(KorpaService);
  protected auth = inject(AuthService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  rezultat = signal<StranicniRezultat<Proizvod> | null>(null);
  kategorije = signal<Kategorija[]>([]);
  opcije = signal<FilterOpcije>({ brendovi: [], obliciOkvira: [], boje: [], vrsteStakla: [] });
  ucitavanje = signal(false);
  poruka = signal<{ tip: 'uspeh' | 'greska'; tekst: string } | null>(null);

  // Stanje filtera (čita se iz URL-a)
  pojam = '';
  kategorijaId: number | null = null;
  brend: string | null = null;
  oblik: string | null = null;
  boja: string | null = null;
  vrstaStakla: string | null = null;
  minCena: number | null = null;
  maxCena: number | null = null;
  samoDostupni = false;
  sort = 'naziv:false';
  strana = 1;
  velicinaStrane = 9;

  ngOnInit(): void {
    this.kategorijeService.sve().subscribe(k => this.kategorije.set(k));
    this.proizvodiService.filteri().subscribe(o => this.opcije.set(o));

    this.route.queryParamMap.subscribe(pm => {
      this.pojam = pm.get('pojam') ?? '';
      const kat = pm.get('kategorija');
      this.kategorijaId = kat ? +kat : null;
      this.brend = pm.get('brend');
      this.oblik = pm.get('oblik');
      this.boja = pm.get('boja');
      this.vrstaStakla = pm.get('staklo');
      const mn = pm.get('minCena'); this.minCena = mn ? +mn : null;
      const mx = pm.get('maxCena'); this.maxCena = mx ? +mx : null;
      this.samoDostupni = pm.get('dostupni') === '1';
      this.sort = pm.get('sort') ?? 'naziv:false';
      const str = pm.get('strana'); this.strana = str ? +str : 1;
      this.ucitaj();
    });
  }

  ucitaj(): void {
    this.ucitavanje.set(true);
    const [sortBy, opad] = this.sort.split(':');
    const filter: ProizvodFilter = {
      pojam: this.pojam || undefined,
      kategorijaId: this.kategorijaId ?? undefined,
      brend: this.brend ?? undefined,
      oblikOkvira: this.oblik ?? undefined,
      boja: this.boja ?? undefined,
      vrstaStakla: this.vrstaStakla ?? undefined,
      minCena: this.minCena ?? undefined,
      maxCena: this.maxCena ?? undefined,
      samoDostupni: this.samoDostupni || undefined,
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

  primeni(): void {
    this.router.navigate(['/katalog'], { queryParams: this.napraviParams(1) });
  }

  izaberiKategoriju(id: number | null): void {
    this.kategorijaId = id;
    this.primeni();
  }

  idiNaStranu(s: number): void {
    const r = this.rezultat();
    if (!r || s < 1 || s > r.ukupnoStrana) return;
    this.router.navigate(['/katalog'], { queryParams: this.napraviParams(s) });
  }

  resetuj(): void {
    this.router.navigate(['/katalog']);
  }

  private napraviParams(strana: number): Record<string, string | number> {
    const q: Record<string, string | number> = {};
    if (this.pojam) q['pojam'] = this.pojam;
    if (this.kategorijaId != null) q['kategorija'] = this.kategorijaId;
    if (this.brend) q['brend'] = this.brend;
    if (this.oblik) q['oblik'] = this.oblik;
    if (this.boja) q['boja'] = this.boja;
    if (this.vrstaStakla) q['staklo'] = this.vrstaStakla;
    if (this.minCena != null) q['minCena'] = this.minCena;
    if (this.maxCena != null) q['maxCena'] = this.maxCena;
    if (this.samoDostupni) q['dostupni'] = 1;
    if (this.sort !== 'naziv:false') q['sort'] = this.sort;
    if (strana > 1) q['strana'] = strana;
    return q;
  }

  get imaFiltera(): boolean {
    return !!(this.pojam || this.kategorijaId != null || this.brend || this.oblik ||
      this.boja || this.vrstaStakla || this.minCena != null || this.maxCena != null || this.samoDostupni);
  }

  dodajUKorpu(p: Proizvod): void {
    if (!this.auth.jePrijavljen()) {
      this.router.navigate(['/prijava'], { queryParams: { povratak: '/katalog' } });
      return;
    }
    this.poruka.set(null);
    this.korpaService.dodaj(p.id, 1).subscribe({
      next: () => this.poruka.set({ tip: 'uspeh', tekst: `„${p.naziv}“ je dodat u korpu.` }),
      error: (e: HttpErrorResponse) =>
        this.poruka.set({ tip: 'greska', tekst: porukaGreske(e, 'Greška pri dodavanju u korpu.') })
    });
  }

  get straneArray(): number[] {
    const r = this.rezultat();
    return r ? Array.from({ length: r.ukupnoStrana }, (_, i) => i + 1) : [];
  }
}
