import { DatePipe } from '@angular/common';
import { Component, ElementRef, OnChanges, OnDestroy, computed, inject, input, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import * as L from 'leaflet';
import { Observable, filter, finalize } from 'rxjs';
import { apiErrors, mediaUrl } from '../../../Core/api';
import { createMap, zoneCircle } from '../../../Core/map';
import { AlertService } from '../../../Core/Services/alert-service';
import { LiveService } from '../../../Core/Services/live-service';
import { LookupService } from '../../../Core/Services/lookup-service';
import { ToastService } from '../../../Core/Services/toast-service';
import { TripDetailsService } from '../../../Core/Services/trip-details-service';
import { Alert } from '../../../Models/alert-dto';
import { Truck } from '../../../Models/fleet-dto';
import { TripDetails } from '../../../Models/trip-dto';
import { EmptyState } from '../../../Shared/Components/empty-state/empty-state';
import { Icon } from '../../../Shared/Components/icon/icon';
import { STATUS, StatusBadge } from '../../../Shared/Components/status-badge/status-badge';
import { TripDatePipe } from '../trip-date-pipe';
import { AssignDialog } from './assign-dialog/assign-dialog';
import { TripReplayPlayer } from './trip-replay/trip-replay';

const TRUCK_SVG = '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M14 18V6a2 2 0 0 0-2-2H4a2 2 0 0 0-2 2v11a1 1 0 0 0 1 1h2"/><path d="M15 18H9"/><path d="M19 18h2a1 1 0 0 0 1-1v-3.65a1 1 0 0 0-.22-.624l-3.48-4.35A1 1 0 0 0 17.52 8H14"/><circle cx="17" cy="18" r="2"/><circle cx="7" cy="18" r="2"/></svg>';
const ALERT_DOT = { Speeding: '#E0601C', RestrictedZone: '#C0266A' };

@Component({
  selector: 'app-trip-details',
  imports: [DatePipe, RouterLink, Icon, StatusBadge, EmptyState, TripDatePipe, TripReplayPlayer, AssignDialog],
  templateUrl: './trip-details.html',
  styleUrl: './trip-details.css',
  host: { '(document:keydown.escape)': 'cancelling.set(false)' },
})
export class TripDetailsPage implements OnChanges, OnDestroy {
  private service = inject(TripDetailsService);
  private lookup = inject(LookupService);
  private toast = inject(ToastService);
  private alertService = inject(AlertService);
  private mapBox = viewChild<ElementRef<HTMLElement>>('map');
  private map?: L.Map;
  private line?: L.Polyline;
  private truckMarker?: L.Marker;

  readonly live = inject(LiveService);

  readonly mediaUrl = mediaUrl;
  readonly labels = STATUS;
  readonly flow = ['Planned', 'Dispatched', 'InTransit', 'Delivered', 'Completed'];
  readonly id = input.required<string>();
  readonly details = signal<TripDetails | null>(null);
  readonly notFound = signal(false);
  readonly truck = signal<Truck | null>(null);
  private alertInfo = signal<Alert[]>([]);
  readonly assigning = signal(false);
  readonly cancelling = signal(false);
  readonly busy = signal(false);
  readonly error = signal('');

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

  // the details answer has no handler or note; /api/alerts has them
  readonly alerts = computed(() =>
    (this.details()?.alerts ?? []).map((a) => {
      const more = this.alertInfo().find((x) => x.id === a.id);
      return { ...a, handledBy: more?.handledBy, note: more?.resolutionNote };
    }),
  );

  readonly driverInitials = computed(() =>
    (this.details()?.driverName ?? '').split(/[\s-]+/).filter(Boolean).map((w) => w[0]).slice(0, 2).join(''),
  );
  readonly driverColor = computed(() => {
    let hue = 0;
    for (const c of this.details()?.driverName ?? '') hue = (hue * 31 + c.charCodeAt(0)) % 360;
    return `hsl(${hue} 32% 38%)`;
  });

  constructor() {
    this.live.start();
    this.live.pings
      .pipe(filter((p) => p.tripId === Number(this.id())), takeUntilDestroyed())
      .subscribe((p) => this.moveTruck([p.latitude, p.longitude]));
    this.live.alerts
      .pipe(filter((a) => a.tripId === Number(this.id())), takeUntilDestroyed())
      .subscribe(() => this.load());
  }

  // runs on the first id and again when a link opens another trip on the same page
  ngOnChanges(): void {
    this.details.set(null);
    this.notFound.set(false);
    this.truck.set(null);
    this.assigning.set(false);
    this.cancelling.set(false);
    this.load();
  }

  ngOnDestroy(): void {
    this.map?.remove();
  }

  dispatch(): void {
    const driver = this.details()?.driverName;
    this.run(this.service.dispatch(Number(this.id())), () => this.toast.show('Trip dispatched', `${driver} has been notified.`));
  }

  close(): void {
    const plate = this.details()?.truckPlate ?? '';
    this.run(this.service.close(Number(this.id())), () =>
      this.toast.show('Trip closed', `${plate} is Available again. Tracking link expires in 24 h.`));
  }

  askCancel(): void {
    this.error.set('');
    this.cancelling.set(true);
  }

  // returns nothing on purpose, so clicks inside the window are not cancelled
  backdropClick(event: MouseEvent): void {
    if (event.target === event.currentTarget) this.cancelling.set(false);
  }

  cancel(reason: string): void {
    if (!reason.trim()) return this.error.set('A reason is required.');
    this.cancelling.set(false);
    const reference = this.trip()?.reference ?? '';
    this.run(this.service.cancel(Number(this.id()), reason.trim()), () => this.toast.show('Trip cancelled', reference, 'warn'));
  }

  assigned(summary: string): void {
    this.assigning.set(false);
    this.toast.show('Assignment saved', summary);
    this.load();
  }

  copy(): void {
    navigator.clipboard.writeText(this.trackingLink()).then(() => this.toast.show('Copied to clipboard'));
  }

  private run(request: Observable<unknown>, done: () => void): void {
    if (this.busy()) return; // a double click must not send the action twice
    this.busy.set(true);
    request.pipe(finalize(() => this.busy.set(false))).subscribe({
      next: () => {
        done();
        this.load();
      },
      error: (e) => {
        this.toast.show('Not done', apiErrors(e)[0], 'err');
        this.load(); // the trip may have changed in the meantime
      },
    });
  }

  private load(): void {
    const id = Number(this.id());
    this.service.details(id).subscribe({
      next: (d) => {
        if (id !== Number(this.id())) return; // a late answer for the previous trip
        this.details.set(d);
        this.lookup.trucks().subscribe((list) => this.truck.set(list.find((t) => t.id === d.trip.truckId) ?? null));
        setTimeout(() => this.draw(d)); // the map's div exists after this
      },
      error: () => this.notFound.set(true),
    });
  }

  private css(name: string): string {
    return getComputedStyle(document.documentElement).getPropertyValue(name).trim();
  }

  private moveTruck(position: L.LatLngTuple): void {
    const d = this.details();
    if (!this.map || d?.trip.status !== 'InTransit') return;
    this.line ??= L.polyline([], { color: this.css('--rs-primary'), weight: 4.5, opacity: 0.9, lineCap: 'round' }).addTo(this.map);
    this.line.addLatLng(position);
    if (this.truckMarker) {
      this.truckMarker.setLatLng(position);
      return;
    }
    const plate = (d.truckPlate ?? '').replace(/[<>&]/g, '');
    const alert = d.alerts.some((a) => a.status === 'Open');
    const icon = L.divIcon({
      className: '',
      iconSize: [40, 40],
      iconAnchor: [20, 20],
      html: `<div class="rs-tk ${alert ? 'rs-alert' : ''}"><span class="rs-tk-pulse"></span><div class="rs-tk-body">${TRUCK_SVG}</div><div class="rs-tk-label">${plate}</div></div>`,
    });
    this.truckMarker = L.marker(position, { icon }).addTo(this.map);
  }

  private draw(d: TripDetails): void {
    const box = this.mapBox();
    this.map?.remove();
    this.map = this.line = this.truckMarker = undefined;
    // finished trips show the replay card, which draws its own map
    if (!box) return this.loadAlertInfo(d);
    const map = (this.map = createMap(box.nativeElement, 12));
    map.scrollWheelZoom.disable();

    const route = d.route.map((p) => [p.latitude, p.longitude] as L.LatLngTuple);
    if (route.length) {
      this.line = L.polyline(route, { color: this.css('--rs-primary'), weight: 4.5, opacity: 0.9, lineCap: 'round' }).addTo(map);
      map.fitBounds(L.latLngBounds(route).pad(0.2), { animate: false });
      this.moveTruck(route[route.length - 1]);
    }

    // the trip has zone ids; their positions come from the zones list
    this.lookup.zones().subscribe((zones) => {
      if (map !== this.map) return; // a newer draw replaced this map
      const points: L.LatLngTuple[] = [];
      for (const stop of d.trip.stops) {
        const z = zones.find((x) => x.id === stop.zoneId);
        if (!z) continue;
        zoneCircle(z).addTo(map);
        const icon = L.divIcon({
          className: '',
          iconSize: [28, 28],
          iconAnchor: [14, 14],
          html: `<div class="rs-stop-mk status-${z.type.toLowerCase()} ${stop.arrivedAt ? 'rs-done' : ''}">${stop.sequence}</div>`,
        });
        L.marker([z.latitude, z.longitude], { icon }).bindTooltip(z.name.replace(/[<>&]/g, '')).addTo(map);
        points.push([z.latitude, z.longitude]);
      }
      if (!route.length && points.length) {
        L.polyline(points, { color: this.css('--rs-faint'), weight: 2.5, dashArray: '6 8' }).addTo(map);
      }
      if (points.length) map.fitBounds(L.latLngBounds([...points, ...route]).pad(0.2), { animate: false });
    });

    this.loadAlertInfo(d, map);
  }

  private loadAlertInfo(d: TripDetails, map?: L.Map): void {
    if (!d.alerts.length) return;
    this.alertService.list({ pageSize: 50 }).subscribe((r) => {
      this.alertInfo.set(r.items);
      if (!map || map !== this.map) return;
      for (const a of r.items.filter((x) => x.tripId === d.trip.id)) {
        L.circleMarker([a.latitude, a.longitude], { radius: 7, color: '#fff', weight: 2, fillColor: ALERT_DOT[a.type], fillOpacity: 1 })
          .bindTooltip(STATUS[a.type].label)
          .addTo(map);
      }
    });
  }
}
