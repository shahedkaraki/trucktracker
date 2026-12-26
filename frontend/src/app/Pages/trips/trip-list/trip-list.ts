import { Component, OnInit, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { Subscription } from 'rxjs';
import { EMPTY_QUERY, TripQuery, TripService } from '../../../Core/Services/trip-service';
import { PagedResult } from '../../../Models/common-dto';
import { TripListItem } from '../../../Models/trip-dto';
import { EmptyState } from '../../../Shared/Components/empty-state/empty-state';
import { Icon } from '../../../Shared/Components/icon/icon';
import { Pager } from '../../../Shared/Components/pager/pager';
import { StatusBadge } from '../../../Shared/Components/status-badge/status-badge';
import { TripDatePipe } from '../trip-date-pipe';

@Component({
  selector: 'app-trip-list',
  imports: [RouterLink, Icon, StatusBadge, Pager, EmptyState, TripDatePipe],
  templateUrl: './trip-list.html',
  styleUrl: './trip-list.css',
})
export class TripList implements OnInit {
  private trips = inject(TripService);
  private request?: Subscription;
  readonly router = inject(Router);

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

  ngOnInit(): void {
    this.load();
  }

  change(part: Partial<TripQuery>): void {
    this.query.update((q) => ({ ...q, page: 1, ...part }));
    this.load();
  }

  open(id: number): void {
    this.router.navigate(['/trips', id]);
  }

  private load(): void {
    const q = this.query();
    // a slower, older answer must not replace a newer one
    this.request?.unsubscribe();
    this.request = this.trips.list(q).subscribe((r) => this.result.set(r));
  }
}
