
import { Component, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { apiErrors } from '../../Core/api';
import { AccountService } from '../../Core/Services/account-service';
import { AuthService } from '../../Core/Services/auth-service';
import { ToastService } from '../../Core/Services/toast-service';
import { User } from '../../Models/user-dto';
import { Avatar } from '../../Shared/Components/avatar/avatar';
import { Icon } from '../../Shared/Components/icon/icon';
import { finalize } from 'rxjs';

@Component({
  selector: 'app-profile',
  imports: [ReactiveFormsModule, Avatar, Icon],
  templateUrl: './profile.html',
  styleUrl: './profile.css',
})
export class Profile {
  private account = inject(AccountService);
  private toast = inject(ToastService);
  private fb = inject(FormBuilder).nonNullable;
  readonly auth = inject(AuthService);
  readonly changing = signal(false);
  private saving = false;

  // Drivers get the phone layout of driver-profile.html.
  readonly phone = this.auth.session()?.role === 'Driver';
  readonly half = this.phone ? 'col-12' : 'col-md-6';
  readonly user = signal<User | null>(null);

  readonly roleIcon = computed(() => {
    const role = this.user()?.role;
    return role === 'Driver' ? 'smartphone' : role === 'Admin' ? 'shield-check' : 'radio-tower';
  });

  // Days left on the licence; the warning shows in the last 60.
  readonly licenceDays = computed(() => {
    const expiry = this.user()?.licenceExpiry;
    return expiry ? Math.round((new Date(expiry).getTime() - Date.now()) / 86400000) : 999;
  });

  readonly form = this.fb.group({
    fullName: ['', [Validators.required, Validators.maxLength(100)]],
    phoneNumber: ['', [Validators.required, Validators.pattern(/^\+?[0-9 -]{7,20}$/)]],
    licenceNumber: [''],
    licenceExpiry: [''],
  });

  readonly password = this.fb.group({
    current: [''],
    next: [''],
    confirm: [''],
  });

  constructor() {
    this.load();
  }

  save(): void {
    if (this.saving) return;
    if (this.form.controls.phoneNumber.invalid) {
      return this.toast.show('Check the phone number', 'Phone number must contain 7 to 20 digits.', 'err');
    }

    const v = this.form.getRawValue();

    this.saving = true;
    this.account
      .updateProfile({
        ...v,
        licenceNumber: v.licenceNumber || null,
        licenceExpiry: v.licenceExpiry || null,
      })
      .pipe(finalize(() => (this.saving = false)))
      .subscribe({
        next: (u) => {
          this.user.set(u);
          this.toast.show('Profile saved');
        },
        error: (e) => this.toast.show('Not saved', apiErrors(e)[0], 'err'),
      });
  }

  changePhoto(input: HTMLInputElement): void {
    const file = input.files?.[0];
    if (!file) return;

    if (!/\.(jpe?g|png|webp)$/i.test(file.name) || file.size > 2 * 1024 * 1024) {
      return this.toast.show(
        'Photo not accepted',
        'Use a JPG, PNG or WEBP image up to 2 MB.',
        'err',
      );
    }

    this.account.uploadPhoto(file).subscribe({
      next: () => {
        this.toast.show('Photo updated');
        this.load();
      },
      error: (e) => this.toast.show('Photo not accepted', apiErrors(e)[0], 'err'),
    });
  }

  changePassword(): void {
    if (this.changing()) return;
    const p = this.password.getRawValue();
    const problem = 'Check the password fields';

    if (p.next && p.next === p.current) {
      return this.toast.show(problem, 'The new password must be different.', 'err');
    }

    if (!p.current || p.next.length < 8) {
      return this.toast.show(problem, 'New password needs 8+ characters.', 'err');
    }

    if (p.next !== p.confirm) {
      return this.toast.show('Passwords do not match', '', 'err');
    }
    this.changing.set(true);
    this.account.changePassword(p.current, p.next).pipe(finalize(() => this.changing.set(false))).subscribe({
      next: () => {
        this.password.reset();
        this.toast.show('Password updated');
      },
      error: (e) => this.toast.show('Not changed', apiErrors(e)[0], 'err'),
    });
  }

  private load(): void {
    this.account.profile().subscribe((u) => {
      this.user.set(u);
      this.form.patchValue({
        ...u,
        licenceNumber: u.licenceNumber ?? '',
        licenceExpiry: u.licenceExpiry ?? '',
      });
    });
  }
}
