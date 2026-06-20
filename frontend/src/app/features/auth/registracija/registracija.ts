import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { AuthService } from '../../../core/services/auth.service';
import { porukaGreske } from '../../../core/util/greske';

@Component({
  selector: 'app-registracija',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './registracija.html',
  styleUrl: './registracija.scss'
})
export class Registracija {
  private fb = inject(FormBuilder);
  private auth = inject(AuthService);
  private router = inject(Router);

  greska = signal<string | null>(null);
  slanje = signal(false);

  forma = this.fb.nonNullable.group({
    ime: ['', [Validators.required, Validators.maxLength(100)]],
    prezime: ['', [Validators.required, Validators.maxLength(100)]],
    email: ['', [Validators.required, Validators.email]],
    lozinka: ['', [Validators.required, Validators.minLength(6)]],
    telefon: [''],
    adresa: ['']
  });

  posalji(): void {
    if (this.forma.invalid) {
      this.forma.markAllAsTouched();
      return;
    }
    this.slanje.set(true);
    this.greska.set(null);
    this.auth.registracija(this.forma.getRawValue()).subscribe({
      next: () => this.router.navigateByUrl('/'),
      error: (e: HttpErrorResponse) => {
        this.greska.set(porukaGreske(e, 'Registracija nije uspela. Pokušajte ponovo.'));
        this.slanje.set(false);
      }
    });
  }
}
