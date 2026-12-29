
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { apiErrors } from '../../../Core/api';
import { AuthService } from '../../../Core/Services/auth-service';
import { ToastService } from '../../../Core/Services/toast-service';
import { Icon } from '../../../Shared/Components/icon/icon';

@Component({
  selector: 'app-forgot-password',
  imports: [ReactiveFormsModule, RouterLink, Icon],
  templateUrl: './forgot-password.html',
  styleUrl: './forgot-password.css',
})
export class ForgotPassword {
  private auth = inject(AuthService);
  private fb = inject(FormBuilder);
  private toast = inject(ToastService);

  readonly busy = signal(false);

  readonly form = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email, Validators.maxLength(150)]],
  });

  submit(): void {
    if (this.busy()) return;

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.toast.show('Invalid email', 'Please enter a valid email address.', 'warn');
      return;
    }

    this.busy.set(true);

    this.auth.forgotPassword(this.form.getRawValue())
      .pipe(finalize(() => this.busy.set(false)))
      .subscribe({
        next: (response) => {
          this.toast.show('Request successful', response.message, 'ok');
        },
        error: (e) => {
          this.toast.show('Request failed', apiErrors(e)[0], 'err');
        },
      });
  }
}
