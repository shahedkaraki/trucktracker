import {
    Component,
    DestroyRef,
    ElementRef,
    afterNextRender,
    inject,
    signal,
    viewChild,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Router } from '@angular/router';
import * as L from 'leaflet';
import { finalize, forkJoin } from 'rxjs';
import { apiErrors } from '../../Core/api';
import { createMap, zoneCircle } from '../../Core/map';
import { AlertService } from '../../Core/Services/alert-service';
import { AlertTripService } from '../../Core/Services/alert-trip-service';
import { AuthService } from '../../Core/Services/auth-service';
import { LiveMapService } from '../../Core/Services/live-map-service';
import { LiveService } from '../../Core/Services/live-service';
import { LookupService } from '../../Core/Services/lookup-service';
import { ToastService } from '../../Core/Services/toast-service';
import { Alert } from '../../Models/alert-dto';
import { LivePing, LiveTruck } from '../../Models/live-dto';
import { TripListItem } from '../../Models/trip-dto';
import { EmptyState } from '../../Shared/Components/empty-state/empty-state';
import { Icon } from '../../Shared/Components/icon/icon';
import { STATUS, StatusBadge } from '../../Shared/Components/status-badge/status-badge';
import { AgoPipe } from '../../Shared/Pipes/ago-pipe';
import { esc, fmtT, truckMarker } from '../../Shared/rs-view';
import { AlertResolve } from '../alerts/alert-resolve/alert-resolve';

@Component({
    selector: 'app-live-map',
    imports: [Icon, StatusBadge, EmptyState, AlertResolve],
    templateUrl: './live-map.html',
    styleUrl: './live-map.css',
})
export class LiveMap {
    private service = inject(LiveMapService);
    private alertService = inject(AlertService);
    private tripInfo = inject(AlertTripService);
    private lookup = inject(LookupService);
    private auth = inject(AuthService);
    private toast = inject(ToastService);
    private router = inject(Router);
    readonly live = inject(LiveService);

    private mapBox = viewChild.required<ElementRef<HTMLElement>>('map');
    private map?: L.Map;
    private markers = new Map<number, L.Marker>();
    private fitted = false;
    private saving = false;
    private ago = new AgoPipe();
    private now = signal(Date.now());

    readonly types = STATUS;
    readonly trucks = signal<LiveTruck[]>([]);
    readonly alerts = signal<Alert[]>([]);
    readonly openCount = signal(0);
    readonly newAlertId = signal(0);
    readonly trips = signal<Record<string, TripListItem | undefined>>({});
    readonly resolving = signal<Alert | null>(null);

    constructor() {
        this.live.pings.pipe(takeUntilDestroyed()).subscribe((p) => this.move(p));
        this.live.alerts.pipe(takeUntilDestroyed()).subscribe((a) => {
            this.toast.show(`New alert: ${this.types[a.type].label}`, a.message, 'warn');
            this.newAlertId.set(a.id);
            this.loadAlerts();
            this.loadTrucks();
        });

        const clock = setInterval(() => this.now.set(Date.now()), 1000);
        const refresh = setInterval(() => this.loadTrucks(), 30_000);
        let resize: ResizeObserver | undefined;

        inject(DestroyRef).onDestroy(() => {
            clearInterval(clock);
            clearInterval(refresh);
            resize?.disconnect();
            this.map?.remove();
        });

        afterNextRender(() => {
            const box = this.mapBox().nativeElement;
            this.map = createMap(box);
            this.map.setView([31.96, 35.94], 12, { animate: false });
            this.map.zoomControl.setPosition('topright');
            this.map.on('popupopen', (e) => this.linkPopup(e.popup));

            resize = new ResizeObserver(() => this.map?.invalidateSize());
            resize.observe(box);

            this.drawZones();
            this.loadTrucks();
            this.loadAlerts();
        });
    }

    since(value: string | null): string {
        this.now();
        return this.ago.transform(value);
    }

    focus(tripId: number): void {
        const marker = this.markers.get(tripId);
        if (!marker) return;
        this.map?.flyTo(marker.getLatLng(), 14, { duration: 0.8 });
        setTimeout(() => marker.openPopup(), 850);
    }

    acknowledge(alert: Alert): void {
        if (this.saving) return;
        this.saving = true;
        this.alertService
            .acknowledge(alert.id)
            .pipe(finalize(() => (this.saving = false)))
            .subscribe({
                next: () => {
                    this.toast.show('Alert acknowledged', `Handled by ${this.auth.session()?.fullName}`);
                    this.loadAlerts();
                    this.loadTrucks();
                },
                error: (e) => this.toast.show('Not done', apiErrors(e)[0], 'err'),
            });
    }

    resolved(): void {
        this.resolving.set(null);
        this.loadAlerts();
        this.loadTrucks();
    }

    private drawZones(): void {
        this.lookup.zones().subscribe((zones) =>
            zones.forEach((z) => {
                const restricted = z.type === 'Restricted';
                zoneCircle(z)
                    .setStyle({
                        weight: restricted ? 2 : 1.5,
                        opacity: 0.9,
                        fillOpacity: restricted ? 0.16 : 0.08,
                    })
                    .unbindTooltip()
                    .bindTooltip(esc(z.name) + (restricted ? ' (Restricted)' : ''), {
                        direction: 'top',
                        sticky: true,
                    })
                    .addTo(this.map!);
            }),
        );
    }

    private loadTrucks(): void {
        this.service.trucks().subscribe((trucks) => {
            this.trucks.set(trucks);
            for (const [tripId, marker] of this.markers) {
                if (!trucks.some((t) => t.tripId === tripId)) {
                    marker.remove();
                    this.markers.delete(tripId);
                }
            }
            trucks.forEach((t) => this.place(t));
            if (!this.fitted && this.markers.size) {
                this.fitted = true;
                this.map?.fitBounds(L.featureGroup([...this.markers.values()]).getBounds().pad(0.35));
            }
        });
    }

    private loadAlerts(): void {
        forkJoin([
            this.alertService.list({ status: 'Open', pageSize: 50 }),
            this.alertService.list({ status: 'Acknowledged', pageSize: 50 }),
        ]).subscribe(([open, acknowledged]) => {
            const list = [...open.items, ...acknowledged.items].sort((a, b) =>
                b.createdAt.localeCompare(a.createdAt),
            );
            this.openCount.set(open.totalCount);
            this.alerts.set(list);
            list.forEach((a) =>
                this.tripInfo
                    .get(a.tripReference)
                    .subscribe((t) => this.trips.update((all) => ({ ...all, [a.tripReference]: t }))),
            );
        });
    }

    private move(ping: LivePing): void {
        if (!this.trucks().some((t) => t.tripId === ping.tripId)) {
            this.loadTrucks();
            return;
        }
        this.trucks.update((list) =>
            list.map((t) =>
                t.tripId === ping.tripId
                    ? {
                        ...t,
                        latitude: ping.latitude,
                        longitude: ping.longitude,
                        speedKmh: ping.speedKmh,
                        lastUpdate: ping.recordedAt,
                    }
                    : t,
            ),
        );
        this.place(this.trucks().find((t) => t.tripId === ping.tripId)!);
    }

    private place(t: LiveTruck): void {
        if (!this.map || t.latitude == null || t.longitude == null) return;
        const icon = truckMarker(t.truckPlate ?? t.reference, t.hasOpenAlert);
        const existing = this.markers.get(t.tripId);
        if (!existing) {
            const marker = L.marker([t.latitude, t.longitude], { icon, zIndexOffset: 1000 })
                .addTo(this.map)
                .bindPopup(() => this.popup(t.tripId));
            this.markers.set(t.tripId, marker);
            return;
        }
        existing.setLatLng([t.latitude, t.longitude]).setIcon(icon);
        if (existing.isPopupOpen()) {
            existing.setPopupContent(this.popup(t.tripId));
            this.linkPopup(existing.getPopup()!);
        }
    }

    private popup(tripId: number): string {
        const t = this.trucks().find((x) => x.tripId === tripId);
        if (!t) return '';
        const row = (label: string, value: string) =>
            `<div class="rs-pr"><span>${label}</span><b>${value}</b></div>`;
        const speed = t.speedKmh ?? 0;
        return (
            `<div class="rs-pop"><h4>${esc(t.truckPlate)}</h4>` +
            row('Driver', esc(t.driverName)) +
            row(
                'Trip',
                `<a href="trips/${t.tripId}" data-trip="${t.tripId}">${esc(t.reference)}</a>`,
            ) +
            row(
                'Speed',
                `<span class="rs-spd ${speed > 90 ? 'rs-hot' : ''}">${t.speedKmh ?? '-'} km/h</span>`,
            ) +
            row('Last update', this.ago.transform(t.lastUpdate)) +
            row('Expected arrival', fmtT(t.expectedArrival)) +
            '</div>'
        );
    }

    private linkPopup(popup: L.Popup): void {
        const link = popup.getElement()?.querySelector<HTMLAnchorElement>('[data-trip]');
        if (!link) return;
        link.onclick = (e) => {
            e.preventDefault();
            this.router.navigate(['/trips', link.dataset['trip']]);
        };
    }
}