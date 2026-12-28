import { Component, ElementRef, OnDestroy, OnInit, computed, inject, input, signal, viewChild } from '@angular/core';
import * as L from 'leaflet';
import { createMap, stopIcon } from '../../Core/map';
import { TrackingService } from '../../Core/Services/tracking-service';
import { PublicTracking } from '../../Models/live-dto';
import { Icon } from '../../Shared/Components/icon/icon';
import { StatusBadge } from '../../Shared/Components/status-badge/status-badge';
import { AgoPipe } from '../../Shared/Pipes/ago-pipe';
import { esc, fmtDT, fmtT, truckMarker } from '../../Shared/rs-view';

const FLOW = ['Dispatched', 'InTransit', 'Delivered'];
const STEPS = [
    { label: 'Dispatched', icon: 'send' },
    { label: 'In transit', icon: 'truck' },
    { label: 'Delivered', icon: 'package-check' },
];
const HEADLINE: Record<string, string> = {
    InTransit: 'On the way',
    Dispatched: 'Preparing to leave',
    Planned: 'Scheduled',
    Cancelled: 'Cancelled',
};

@Component({
    selector: 'app-track',
    imports: [Icon, StatusBadge],
    templateUrl: './track.html',
    styleUrl: './track.css',
})
export class Track implements OnInit, OnDestroy {
    private service = inject(TrackingService);
    private mapBox = viewChild<ElementRef<HTMLElement>>('map');
    private map?: L.Map;
    private layer = L.layerGroup();
    private timer?: ReturnType<typeof setInterval>;
    private clock?: ReturnType<typeof setInterval>;
    private ago = new AgoPipe();
    private now = signal(Date.now());

    readonly token = input.required<string>();
    readonly data = signal<PublicTracking | null>(null);
    readonly expired = signal(false);
    readonly online = signal(true);
    readonly dark = signal(document.documentElement.getAttribute('data-bs-theme') === 'dark');
    readonly steps = STEPS;
    readonly headline = HEADLINE;
    readonly fmtT = fmtT;
    readonly fmtDT = fmtDT;

    readonly current = computed(() => {
        const status = this.data()?.status ?? '';
        return status === 'Completed' ? 3 : FLOW.indexOf(status);
    });
    readonly reached = computed(() => this.data()?.stops.filter((s) => s.arrivedAt).length ?? 0);
    readonly next = computed(() => {
        const d = this.data();
        return d?.status === 'InTransit' ? d.stops.findIndex((s) => !s.arrivedAt) : -1;
    });

    ngOnInit(): void {
        this.load();
        this.timer = setInterval(() => this.load(), 10_000);
        this.clock = setInterval(() => this.now.set(Date.now()), 1000);
    }

    ngOnDestroy(): void {
        clearInterval(this.timer);
        clearInterval(this.clock);
        this.map?.remove();
    }

    since(value: string): string {
        this.now();
        return this.ago.transform(value);
    }

    day(value: string): string {
        return new Date(value).toLocaleDateString('en-GB', {
            weekday: 'long',
            day: 'numeric',
            month: 'long',
        });
    }

    toggleTheme(): void {
        const theme = this.dark() ? 'light' : 'dark';
        document.documentElement.setAttribute('data-bs-theme', theme);
        localStorage.setItem('roadsight-theme', theme);
        this.dark.set(theme === 'dark');
    }

    private load(): void {
        this.service.get(this.token()).subscribe({
            next: (d) => {
                this.online.set(true);
                this.data.set(d);
                setTimeout(() => this.draw(d));
            },
            error: (e) => {
                this.online.set(false);
                if (e.status === 404 || e.status === 400) {
                    this.expired.set(true);
                    clearInterval(this.timer);
                }
            },
        });
    }

    private draw(d: PublicTracking): void {
        const box = this.mapBox();
        if (!box) return;
        const position = d.status === 'InTransit' ? d.lastPosition : null;
        if (!this.map) {
            this.map = createMap(box.nativeElement, 12);
            this.map.scrollWheelZoom.disable();
            this.layer.addTo(this.map);
            const points = d.stops.map((s) => [s.latitude, s.longitude] as L.LatLngTuple);
            if (position) points.push([position.latitude, position.longitude]);
            if (points.length) this.map.fitBounds(L.latLngBounds(points).pad(0.25));
        }
        this.layer.clearLayers();
        d.stops.forEach((s) =>
            this.layer.addLayer(
                L.marker([s.latitude, s.longitude], { icon: stopIcon(s.sequence, !!s.arrivedAt) }).bindTooltip(
                    esc(s.zoneName),
                ),
            ),
        );
        if (position) {
            this.layer.addLayer(
                L.marker([position.latitude, position.longitude], { icon: truckMarker(null, false) }),
            );
        }
    }
}