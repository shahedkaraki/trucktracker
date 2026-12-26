import { DatePipe } from '@angular/common';
import { Component, OnChanges, computed, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { mediaUrl } from '../../../Core/api';
import { LookupService } from '../../../Core/Services/lookup-service';
import { ToastService } from '../../../Core/Services/toast-service';
import { TripDetailsService } from '../../../Core/Services/trip-details-service';
import { Truck } from '../../../Models/fleet-dto';
import { TripDetails } from '../../../Models/trip-dto';
import { EmptyState } from '../../../Shared/Components/empty-state/empty-state';
import { Icon } from '../../../Shared/Components/icon/icon';
import { STATUS, StatusBadge } from '../../../Shared/Components/status-badge/status-badge';
import { TripDatePipe } from '../trip-date-pipe';
import { TripReplayPlayer } from './trip-replay/trip-replay';

@Component({
  selector: 'app-trip-details',
  imports: [DatePipe, RouterLink, Icon, StatusBadge, EmptyState, TripDatePipe, TripReplayPlayer],
  templateUrl: './trip-details.html',
  styleUrl: './trip-details.css',
})
export class TripDetailsPage implements OnChanges {
  private service = inject(TripDetailsService);
  private lookup = inject(LookupService);
  private toast = inject(ToastService);

  readonly mediaUrl = mediaUrl;
  readonly labels = STATUS;
  readonly flow = ['Planned', 'Dispatched', 'InTransit', 'Delivered', 'Completed'];
  readonly id = input.required<string>();
  readonly details = signal<TripDetails | null>(null);
  readonly notFound = signal(false);
  readonly truck = signal<Truck | null>(null);

  readonly trip = computed(() => this.details()?.trip ?? null);
  readonly step = computed(() => this.flow.indexOf(this.trip()?.status ?? ''));
  readonly trackingLink = computed(() => `${location.origin}/track/${this.trip()?.trackingToken}`);
  readonly onTime = computed(() => {
    const d = this.details();
    return !!d?.deliveredAt && new Date(d.deliveredAt) <= new Date(d.trip.expectedArrival);
  });

  // the stops timeline of the template: which stops are done and which one is next
  readonly stops = computed(() => {
    const trip = this.trip();
    if (!trip) return [];
    const list = trip.stops.map((s) => {
      const delivery = s.zoneType === 'Delivery';
      const pod = !!(s.podPhotoUrl || s.receiverName);
      return { ...s, delivery, pod, done: !!s.arrivedAt && (!delivery || pod) };
    });
    const next = list.findIndex((s) => !s.done);
    return list.map((s, i) => ({ ...s, next: trip.status === 'InTransit' && i === next }));
  });

  readonly driverInitials = computed(() =>
    (this.details()?.driverName ?? '').split(/[\s-]+/).filter(Boolean).map((w) => w[0]).slice(0, 2).join(''),
  );
  readonly driverColor = computed(() => {
    let hue = 0;
    for (const c of this.details()?.driverName ?? '') hue = (hue * 31 + c.charCodeAt(0)) % 360;
    return `hsl(${hue} 32% 38%)`;
  });

  // runs on the first id and again when a link opens another trip on the same page
  ngOnChanges(): void {
    this.details.set(null);
    this.notFound.set(false);
    this.truck.set(null);
    this.load();
  }

  copy(): void {
    navigator.clipboard.writeText(this.trackingLink()).then(() => this.toast.show('Copied to clipboard'));
  }

  private load(): void {
    const id = Number(this.id());
    this.service.details(id).subscribe({
      next: (d) => {
        if (id !== Number(this.id())) return; // a late answer for the previous trip
        this.details.set(d);
        this.lookup.trucks().subscribe((list) => this.truck.set(list.find((t) => t.id === d.trip.truckId) ?? null));
      },
      error: () => this.notFound.set(true),
    });
  }
}
