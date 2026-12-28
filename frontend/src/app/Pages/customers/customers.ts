import { Component, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Observable, Subject, debounceTime, finalize } from 'rxjs';
import { apiErrors } from '../../Core/api';
import { CustomerQuery, CustomerService } from '../../Core/Services/customer-service';
import { LookupService } from '../../Core/Services/lookup-service';
import { ToastService } from '../../Core/Services/toast-service';
import { PagedResult } from '../../Models/common-dto';
import { Customer } from '../../Models/fleet-dto';
import { EmptyState } from '../../Shared/Components/empty-state/empty-state';
import { Icon } from '../../Shared/Components/icon/icon';
import { Modal } from '../../Shared/Components/modal/modal';
import { Pager } from '../../Shared/Components/pager/pager';

@Component({
  selector: 'app-customers',
  imports: [ReactiveFormsModule, RouterLink, Icon, Modal, Pager, EmptyState],
  templateUrl: './customers.html',
  styleUrl: './customers.css',
})
export class Customers {
  private service = inject(CustomerService);
  private lookup = inject(LookupService);
  private toast = inject(ToastService);

  readonly query = signal<CustomerQuery>({
    page: 1,
    pageSize: 10,
    search: '',
    isActive: '',
    desc: false,
  });

  readonly result = signal<PagedResult<Customer> | null>(null);
  readonly zoneCounts = signal<Record<number, number>>({});
  readonly open = signal(false);
  readonly editing = signal<Customer | null>(null);
  readonly errors = signal<string[]>([]);
  readonly search$ = new Subject<string>();
  readonly saving = signal(false);

  readonly form = inject(FormBuilder).nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(150)]],
    phone: ['', [Validators.required, Validators.pattern(/^\+?[0-9 -]{7,20}$/)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(150)]],
    isActive: [true],
  });

  constructor() {
    this.search$
      .pipe(debounceTime(300), takeUntilDestroyed())
      .subscribe(search => this.change({ search }));

    this.load();
  }

  change(part: Partial<CustomerQuery>): void {
    this.query.update(q => ({ ...q, page: 1, ...part }));
    this.load();
  }

  goTo(page: number): void {
    this.change({ page });
  }

  edit(customer: Customer | null): void {
    this.editing.set(customer);
    this.errors.set([]);
    this.form.reset(customer ?? { name: '', phone: '', email: '', isActive: true });
    this.open.set(true);
  }

  save(): void {
    if (this.saving()) return;
    const c = this.form.controls;
    const errors: string[] = [];

    if (c.name.invalid) errors.push('Name is required (up to 150 characters).');
    if (c.phone.invalid) errors.push('Phone number must contain 7 to 20 digits.');
    if (c.email.invalid) errors.push('Enter a valid email.');

    this.errors.set(errors);

    if (errors.length) return;

    const value = this.form.getRawValue();
    const current = this.editing();

    const request: Observable<unknown> = current
      ? this.service.update(current.id, value)
      : this.service.create(value);

    this.saving.set(true);

    request.pipe(finalize(() => this.saving.set(false))).subscribe({
      next: () => this.finish(current ? 'Customer updated' : 'Customer added', value.name),
      error: e => this.errors.set(apiErrors(e)),
    });
  }

  private removing = false;

  remove(): void {
    if (this.removing) return;
    this.removing = true;

    const current = this.editing()!;

    this.service.delete(current.id).pipe(finalize(() => (this.removing = false))).subscribe({
      next: () => {
        const result = this.result();

        if (result?.items.length === 1 && this.query().page > 1) {
          this.query.update(q => ({ ...q, page: q.page - 1 }));
        }

        this.finish('Customer deleted', current.name, 'warn');
      },
      error: e => this.toast.show('Cannot delete', apiErrors(e)[0], 'err'),
    });
  }

  private finish(title: string, message: string, kind: 'ok' | 'warn' = 'ok'): void {
    this.open.set(false);
    this.toast.show(title, message, kind);
    this.load();
  }

  private load(): void {
    this.service.list(this.query()).subscribe(r => {
      this.result.set(r);

      r.items.forEach(c =>
        this.lookup.customerZones(c.id).subscribe(zones =>
          this.zoneCounts.update(counts => ({ ...counts, [c.id]: zones.length }))
        )
      );
    });
  }
}
