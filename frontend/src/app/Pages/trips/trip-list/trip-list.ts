import { Component, OnInit, computed, inject, input, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { Router, RouterLink } from '@angular/router';
import { Subscription, forkJoin, map } from 'rxjs';
import { LookupService } from '../../../Core/Services/lookup-service';
import { EMPTY_QUERY, TripQuery, TripService } from '../../../Core/Services/trip-service';
import { PagedResult } from '../../../Models/common-dto';
import { TripListItem } from '../../../Models/trip-dto';
import { EmptyState } from '../../../Shared/Components/empty-state/empty-state';
import { Icon } from '../../../Shared/Components/icon/icon';
import { Pager } from '../../../Shared/Components/pager/pager';
import { STATUS, StatusBadge } from '../../../Shared/Components/status-badge/status-badge';
import { TripDatePipe } from '../trip-date-pipe';

@Component({
  selector: 'app-trip-list',
  imports: [RouterLink, Icon, StatusBadge, Pager, EmptyState, TripDatePipe],
  templateUrl: './trip-list.html',
  styleUrl: './trip-list.css',
})
export class TripList implements OnInit {
  private trips = inject(TripService);
  private lookup = inject(LookupService);
  private request?: Subscription;
  readonly router = inject(Router);

  readonly status = input<string>(); // filled from ?status= in the address
  readonly statuses = ['Planned', 'Dispatched', 'InTransit', 'Delivered', 'Completed', 'Cancelled'];
  readonly labels = STATUS;
  readonly columns: { key: TripQuery['sortBy'] | null; label: string }[] = [
    { key: 'reference', label: 'Reference' },
    { key: 'customer', label: 'Customer' },
    { key: null, label: 'Truck · Driver' },
    { key: 'plannedStart', label: 'Planned start' },
    { key: null, label: 'Expected arrival' },
    { key: null, label: 'Status' },
  ];
  readonly query = signal<TripQuery>({ ...EMPTY_QUERY });
  readonly result = signal<PagedResult<TripListItem> | null>(null);
  readonly counts = signal<Record<string, number>>({});
  readonly total = computed(() => Object.values(this.counts()).reduce((sum, n) => sum + n, 0));
  readonly customers = toSignal(this.lookup.allCustomers(), { initialValue: [] });
  readonly trucks = toSignal(this.lookup.trucks(), { initialValue: [] });
  readonly drivers = toSignal(this.lookup.drivers(), { initialValue: [] });

  ngOnInit(): void {
    this.change({ status: this.status() ?? '' });
    const requests = this.statuses.map((status) =>
      this.trips
        .list({ ...EMPTY_QUERY, status, pageSize: 1 })
        .pipe(map((r) => [status, r.totalCount] as const)),
    );
    forkJoin(requests).subscribe((pairs) => this.counts.set(Object.fromEntries(pairs)));
  }

  change(part: Partial<TripQuery>): void {
    this.query.update((q) => ({ ...q, page: 1, ...part }));
    this.load();
  }

  reset(): void {
    this.query.set({ ...EMPTY_QUERY });
    this.load();
  }

  sort(sortBy: TripQuery['sortBy'] | null): void {
    if (!sortBy) return;
    this.change({ sortBy, desc: this.query().sortBy === sortBy ? !this.query().desc : false });
  }

  open(id: number): void {
    this.router.navigate(['/trips', id]);
  }

  private load(): void {
    const q = this.query();
    // the chosen days are local days, and the whole "to" day must be included
    const from = q.from ? new Date(`${q.from}T00:00:00`).toISOString() : '';
    const to = q.to ? new Date(`${q.to}T23:59:59.999`).toISOString() : '';
    // a slower, older answer must not replace a newer one
    this.request?.unsubscribe();
    this.request = this.trips.list({ ...q, from, to }).subscribe((r) => this.result.set(r));
  }
}
