import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { AuthService } from '../../../core/services/auth.service';
import { porukaGreske } from '../../../core/util/greske';

@Component({
  selector: 'app-prijava',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './prijava.html',
  styleUrl: './prijava.scss'
})
export class Prijava {
  private fb = inject(FormBuilder);
  private auth = inject(AuthService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  greska = signal<string | null>(null);
  slanje = signal(false);

  forma = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    lozinka: ['', [Validators.required]]
  });

  posalji(): void {
    if (this.forma.invalid) {
      this.forma.markAllAsTouched();
      return;
    }
    this.slanje.set(true);
    this.greska.set(null);
    this.auth.prijava(this.forma.getRawValue()).subscribe({
      next: () => {
        const povratak = this.route.snapshot.queryParamMap.get('povratak') || '/';
        this.router.navigateByUrl(povratak);
      },
      error: (e: HttpErrorResponse) => {
        this.greska.set(porukaGreske(e, 'Prijava nije uspela. Pokušajte ponovo.'));
        this.slanje.set(false);
      }
    });
  }
}
