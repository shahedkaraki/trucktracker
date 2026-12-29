import { Component, inject, signal } from '@angular/core';
import { AbstractControl, FormBuilder, ReactiveFormsModule, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { apiErrors } from '../../../Core/api';
import { AuthService } from '../../../Core/Services/auth-service';
import { Icon } from '../../../Shared/Components/icon/icon';
import { ToastService } from '../../../Core/Services/toast-service';
import { finalize } from 'rxjs';

const passwordMatchValidator: ValidatorFn = (control: AbstractControl): ValidationErrors | null => {
  const password = control.get('password')?.value;
  const confirmPassword = control.get('confirmPassword')?.value;

  return password === confirmPassword ? null : { passwordMismatch: true };
};

@Component({
  selector: 'app-register',
  imports: [ReactiveFormsModule, RouterLink, Icon],
  templateUrl: './register.html',
  styleUrl: './register.css',
})
export class Register {
  private auth = inject(AuthService);
  private router = inject(Router);
  private fb = inject(FormBuilder);
  private toast = inject(ToastService);

  readonly error = signal('');
  readonly busy = signal(false);
  readonly showPassword = signal(false);
  readonly showConfirmPassword = signal(false);

  readonly form = this.fb.nonNullable.group({
    fullName: ['', [Validators.required, Validators.maxLength(100)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(150)]],
    phoneNumber: ['', [Validators.required, Validators.maxLength(20)]],
    password: ['', [Validators.required, Validators.minLength(8)]],
    confirmPassword: ['', Validators.required],
  }, { validators: passwordMatchValidator });

submit(): void {
  this.error.set('');

  if (this.form.invalid) {
    this.form.markAllAsTouched();
    return;
  }

  if (this.busy()) return;

  this.busy.set(true);

 this.auth.register(this.form.getRawValue())
  .pipe(finalize(() => this.busy.set(false)))
  .subscribe({
    next: () => {
      this.toast.show(
        'Registration successful',
        'Your account has been created. You can now sign in.',
        'ok'
      );

      this.router.navigateByUrl('/login');
    },
    error: (e) => {
      const message = apiErrors(e)[0] || 'Registration failed. Please try again.';
      this.toast.show('Registration failed', message, 'err');
    },
  });
}
}
