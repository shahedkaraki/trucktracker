
import { formatDate } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { map } from 'rxjs';
import { AuditQuery, AuditService } from '../../Core/Services/audit-service';
import { UserService } from '../../Core/Services/user-service';
import { PagedResult } from '../../Models/common-dto';
import { AuditLog as AuditEntry } from '../../Models/user-dto';
import { EmptyState } from '../../Shared/Components/empty-state/empty-state';
import { Pager } from '../../Shared/Components/pager/pager';

@Component({
  selector: 'app-audit-log',
  imports: [Pager, EmptyState],
  templateUrl: './audit-log.html',
  styleUrl: './audit-log.css',
})
export class AuditLog {
  private service = inject(AuditService);

  readonly actions = [
    'TripCreated',
    'TripAssigned',
    'TripCancelled',
    'RoleChanged',
    'UserDeactivated',
    'AlertResolved',
    'ZoneAdded',
    'ZoneModified',
    'ZoneDeleted',
  ];

  readonly users = toSignal(
    inject(UserService)
      .list({ page: 1, pageSize: 50, search: '', role: '' })
      .pipe(map((r) => r.items.filter((u) => u.role !== 'Driver'))),
    { initialValue: [] },
  );

  readonly query = signal<AuditQuery>({
    page: 1,
    pageSize: 20,
    userId: '',
    action: '',
    from: '',
    to: '',
  });

  readonly result = signal<PagedResult<AuditEntry> | null>(null);

  constructor() {
    this.load();
  }

  change(part: Partial<AuditQuery>): void {
    this.query.update((q) => ({ ...q, page: 1, ...part }));
    this.load();
  }

  when(value: string): string {
    const date = new Date(value);

    const isDay = (offset: number) =>
      new Date(Date.now() + offset * 86400000).toDateString() ===
      date.toDateString();

    const day = isDay(0)
      ? 'Today'
      : isDay(-1)
        ? 'Yesterday'
        : formatDate(date, 'dd MMM', 'en-US');

    return `${day}, ${formatDate(date, 'HH:mm', 'en-US')}`;
  }

  private load(): void {
  const q = this.query();

  const from = q.from
    ? new Date(`${q.from}T00:00:00`).toISOString()
    : '';

  const to = q.to
    ? new Date(`${q.to}T23:59:59.999`).toISOString()
    : '';

  this.service.list({ ...q, from, to }).subscribe((r) => this.result.set(r));
}
}
