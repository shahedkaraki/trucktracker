import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { apiErrors } from '../../../Core/api';
import { AuthService } from '../../../Core/Services/auth-service';
import { Icon } from '../../../Shared/Components/icon/icon';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule, RouterLink, Icon],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  private auth = inject(AuthService);
  private router = inject(Router);

  readonly error = signal('');
  readonly busy = signal(false);
  readonly showPassword = signal(false);
  readonly form = inject(FormBuilder).nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', Validators.required],
  });

  submit(): void {
    if (this.form.invalid) {
      this.error.set('Enter your email and password.');
      return;
    }
    this.busy.set(true);
    this.auth.login(this.form.getRawValue()).subscribe({
      next: (s) => this.router.navigateByUrl(s.mustChangePassword ? '/change-password' : this.auth.homeUrl()),
      error: (e) => {
        this.busy.set(false);
        this.error.set(e.status === 429 ? 'Too many attempts. Wait a minute and try again.' : apiErrors(e)[0]);
      },
    });
  }
}
