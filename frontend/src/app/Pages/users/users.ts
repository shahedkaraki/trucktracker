
import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Observable, Subscription, finalize } from 'rxjs';
import { apiErrors } from '../../Core/api';
import { AuthService } from '../../Core/Services/auth-service';
import { ToastService } from '../../Core/Services/toast-service';
import { UserService } from '../../Core/Services/user-service';
import { PagedResult, Role } from '../../Models/common-dto';
import { User } from '../../Models/user-dto';
import { Avatar } from '../../Shared/Components/avatar/avatar';
import { Icon } from '../../Shared/Components/icon/icon';
import { Modal } from '../../Shared/Components/modal/modal';
import { Pager } from '../../Shared/Components/pager/pager';

const temporaryPassword = () =>
  `Rs-${Math.random().toString(36).slice(2, 6)}${Math.floor(10 + Math.random() * 89)}!`;

@Component({
  selector: 'app-users',
  imports: [DatePipe, ReactiveFormsModule, Avatar, Icon, Modal, Pager],
  templateUrl: './users.html',
  styleUrl: './users.css',
})
export class Users {
  private service = inject(UserService);
  private toast = inject(ToastService);
  private request?: Subscription;
  readonly me = inject(AuthService).session()!.userId;

  readonly roles: Role[] = ['Admin', 'Dispatcher', 'Driver'];
  readonly roleButtons: { role: Role; icon: string }[] = [
    { role: 'Driver', icon: 'smartphone' },
    { role: 'Dispatcher', icon: 'radio-tower' },
    { role: 'Admin', icon: 'shield-check' },
  ];

  readonly query = signal({ page: 1, pageSize: 10, search: '', role: '' });
  readonly result = signal<PagedResult<User> | null>(null);
  readonly open = signal(false);
  readonly role = signal<Role>('Driver');
  readonly toDeactivate = signal<User | null>(null);
  readonly errors = signal<string[]>([]);
  readonly saving = signal(false);

  readonly form = inject(FormBuilder).nonNullable.group({
    fullName: ['', [Validators.required, Validators.maxLength(100)]],
    email: ['', [Validators.required, Validators.email]],
    phoneNumber: ['', [Validators.required, Validators.pattern(/^\+?[0-9 -]{7,20}$/)]],
    temporaryPassword: [''],
    licenceNumber: [''],
    licenceExpiry: [''],
  });

  constructor() {
    this.load();
  }

  change(part: Partial<{ page: number; search: string; role: string }>): void {
    this.query.update((q) => ({ ...q, page: 1, ...part }));
    this.load();
  }

  expired(date: string | null): boolean {
    return !!date && date < new Date().toLocaleDateString('en-CA');
  }

  create(): void {
    this.errors.set([]);
    this.role.set('Driver');
    this.form.reset({ temporaryPassword: temporaryPassword() });
    this.open.set(true);
  }

  newPassword(): void {
    this.form.patchValue({ temporaryPassword: temporaryPassword() });
  }

  copyPassword(): void {
    navigator.clipboard?.writeText(this.form.getRawValue().temporaryPassword).catch(() => {});
    this.toast.show('Password copied');
  }

  save(): void {
    if (this.saving()) return;

    const c = this.form.controls;
    const errors: string[] = [];

    if (c.fullName.invalid) errors.push('Full name is required.');
    if (c.email.invalid) errors.push('Enter a valid email.');
    if (c.phoneNumber.invalid) errors.push('Phone number must contain 7 to 20 digits.');

    this.errors.set(errors);
    if (errors.length) return;

    const v = this.form.getRawValue();
    const role = this.role();
    const driver = role === 'Driver';

    this.saving.set(true);

    this.service
      .create({
        ...v,
        role,
        licenceNumber: driver ? v.licenceNumber || null : null,
        licenceExpiry: driver ? v.licenceExpiry || null : null,
      })
      .pipe(finalize(() => this.saving.set(false)))
      .subscribe({
        next: () => {
          this.open.set(false);
          this.toast.show(
            'Account created',
            `${v.fullName} · ${role}. Share the temporary password securely.`,
          );
          this.load();
        },
        error: (e) => this.errors.set(apiErrors(e)),
      });
  }
  changeRole(user: User, role: string): void {
    this.after(
      this.service.changeRole(user.id, role as Role),
      'Role changed',
      `${user.fullName}: ${user.role} → ${role}`,
    );
  }

  private reactivating = new Set<number>();

  reactivate(user: User): void {
    if (this.reactivating.has(user.id)) return;
    this.reactivating.add(user.id);
    const request = this.service
      .setActive(user.id, true)
      .pipe(finalize(() => this.reactivating.delete(user.id)));
    this.after(request, 'Account reactivated', user.fullName);
  }

  deactivate(user: User): void {
    this.toDeactivate.set(null);
    this.after(
      this.service.setActive(user.id, false),
      'Account deactivated',
      user.fullName,
      'warn',
    );
  }

  private after(
    request: Observable<unknown>,
    title: string,
    message: string,
    kind: 'ok' | 'warn' = 'ok',
  ): void {
    request.subscribe({
      next: () => {
        this.toast.show(title, message, kind);
        this.load();
      },
      error: (e) => {
        this.toast.show('Not changed', apiErrors(e)[0], 'err');
        this.result.set(null);
        this.load();
      },
    });
  }

  private load(): void {
    this.request?.unsubscribe();
    this.request = this.service.list(this.query()).subscribe((r) => this.result.set(r));
  }
}
