import { Component, inject, signal } from '@angular/core';
import { AbstractControl, FormBuilder, ReactiveFormsModule, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { apiErrors } from '../../../Core/api';
import { AuthService } from '../../../Core/Services/auth-service';
import { ToastService } from '../../../Core/Services/toast-service';
import { Icon } from '../../../Shared/Components/icon/icon';

const passwordMatchValidator: ValidatorFn = (control: AbstractControl): ValidationErrors | null => {
  const password = control.get('password')?.value;
  const confirmPassword = control.get('confirmPassword')?.value;

  return password === confirmPassword ? null : { passwordMismatch: true };
};

@Component({
  selector: 'app-reset-password',
  imports: [ReactiveFormsModule, RouterLink, Icon],
  templateUrl: './reset-password.html',
  styleUrl: './reset-password.css',
})
export class ResetPassword {
  private auth = inject(AuthService);
  private fb = inject(FormBuilder);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private toast = inject(ToastService);

  readonly busy = signal(false);
  readonly showPassword = signal(false);
  readonly showConfirmPassword = signal(false);

  private readonly token = this.route.snapshot.queryParamMap.get('token') ?? '';

  readonly form = this.fb.nonNullable.group({
    password: ['', [Validators.required, Validators.minLength(8)]],
    confirmPassword: ['', Validators.required],
  }, { validators: passwordMatchValidator });

  submit(): void {
    if (this.busy()) return;

    if (!this.token) {
      this.toast.show('Invalid reset link', 'The password reset link is missing its token.', 'err');
      return;
    }

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.toast.show('Invalid password', 'Check the password requirements and make sure both passwords match.', 'warn');
      return;
    }

    this.busy.set(true);

    const request = {
      token: this.token,
      ...this.form.getRawValue(),
    };

    this.auth.resetPassword(request)
      .pipe(finalize(() => this.busy.set(false)))
      .subscribe({
        next: (response) => {
          this.toast.show('Password reset successful', response.message);
          this.router.navigateByUrl('/login');
        },
        error: (e) => {
          this.toast.show('Password reset failed', apiErrors(e)[0], 'err');
        },
      });
  }
}
