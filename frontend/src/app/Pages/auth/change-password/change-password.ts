import { Component, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { finalize } from 'rxjs';
import { apiErrors } from '../../../Core/api';
import { AccountService } from '../../../Core/Services/account-service';
import { AuthService } from '../../../Core/Services/auth-service';
import { ToastService } from '../../../Core/Services/toast-service';
import { Icon } from '../../../Shared/Components/icon/icon';

@Component({
  selector: 'app-change-password',
  imports: [Icon],
  templateUrl: './change-password.html',
  styleUrl: './change-password.css',
})
export class ChangePassword {
  private account = inject(AccountService);
  private router = inject(Router);
  private toast = inject(ToastService);
  private auth = inject(AuthService);

  readonly firstName = this.auth.session()?.fullName.split(' ')[0] ?? 'there';
  readonly current = signal('');
  readonly next = signal('');
  readonly confirm = signal('');
  readonly error = signal('');
  readonly saving = signal(false);

  readonly longEnough = computed(() => this.next().length >= 8);

  readonly different = computed(
    () => this.next().length > 0 && this.next() !== this.current()
  );

  readonly strength = computed(() => {
    if (!this.next()) return 0;

    const passed = Number(this.longEnough()) + Number(this.different());

    if (passed < 2) return 1;

    return this.next().length >= 12 ? 4 : 3;
  });

  readonly strengthColor = computed(() =>
    this.strength() < 2
      ? 'var(--rs-danger)'
      : this.strength() < 3
        ? 'var(--rs-warning)'
        : 'var(--rs-success)'
  );

  save(): void {
    if (this.saving()) return;

    if (!this.longEnough() || !this.different()) {
      this.error.set('Your new password does not meet the rules.');
      return;
    }

    if (this.next() !== this.confirm()) {
      this.error.set('Passwords do not match.');
      return;
    }

    this.error.set('');
    this.saving.set(true);

    this.account
      .changePassword(this.current(), this.next())
      .pipe(finalize(() => this.saving.set(false)))
      .subscribe({
        next: () => {
          this.auth.passwordChanged();
          this.toast.show('Password changed', 'You are signed in.');
          this.router.navigateByUrl(this.auth.homeUrl());
        },
        error: (e) => this.error.set(apiErrors(e)[0]),
      });
  }
}