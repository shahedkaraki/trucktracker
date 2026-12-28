import { DatePipe, DecimalPipe } from "@angular/common";
import {
  Component,
  ElementRef,
  OnDestroy,
  OnInit,
  computed,
  inject,
  input,
  signal,
  viewChild,
} from "@angular/core";
import * as L from "leaflet";
import { catchError, forkJoin, of } from "rxjs";
import { createMap, zoneCircle } from "../../../../Core/map";
import {
  ReplayService,
  ReplayStop,
} from "../../../../Core/Services/replay-service";
import { RoutePoint, TripReplay } from "../../../../Models/trip-dto";
import { Icon } from "../../../../Shared/Components/icon/icon";
import { STATUS } from "../../../../Shared/Components/status-badge/status-badge";
const ALERT_COLOR = { Speeding: "#E0601C", RestrictedZone: "#C0266A" };
const cssColor = (name: string): string =>
  getComputedStyle(document.documentElement).getPropertyValue(name).trim();
@Component({
  selector: "app-trip-replay",
  imports: [DatePipe, DecimalPipe, Icon],
  templateUrl: "./trip-replay.html",
  styleUrl: "./trip-replay.css",
})
export class TripReplayPlayer implements OnInit, OnDestroy {
  private service = inject(ReplayService);
  private mapBox = viewChild.required<ElementRef<HTMLElement>>("map");
  private map?: L.Map;
  private marker?: L.CircleMarker;
  private timer?: ReturnType<typeof setInterval>;
  readonly tripId = input.required<number>();
  readonly points = signal<RoutePoint[]>([]);
  readonly playing = signal(false);
  readonly frame = signal(0);
  readonly point = computed(() => this.points()[this.frame()]);
  ngOnInit(): void {
    forkJoin({
      replay: this.service.get(this.tripId()).pipe(catchError(() => of(null))),
      stops: this.service
        .stops(this.tripId())
        .pipe(catchError(() => of([] as ReplayStop[]))),
    }).subscribe(({ replay, stops }) => {
      this.points.set(replay?.points ?? []);
      this.draw(replay, stops);
    });
  }
  ngOnDestroy(): void {
    this.pause();
    this.map?.remove();
  }
  toggle(): void {
    if (this.playing()) return this.pause();
    const last = this.points().length - 1;
    if (this.frame() >= last) this.seek(0);
    this.playing.set(true);
    this.timer = setInterval(() => {
      this.seek(this.frame() + 1);
      if (this.frame() >= last) this.pause();
    }, 400);
  }
  drag(value: string): void {
    this.pause();
    this.seek(Number(value));
  }
  private seek(index: number): void {
    this.frame.set(index);
    const p = this.points()[index];
    if (p) this.marker?.setLatLng([p.latitude, p.longitude]);
  }
  private pause(): void {
    clearInterval(this.timer);
    this.playing.set(false);
  }
  private draw(replay: TripReplay | null, stops: ReplayStop[]): void {
    const element = this.mapBox().nativeElement;
    if (!element.isConnected) return;
    const map = (this.map = createMap(element, 12));
    map.scrollWheelZoom.disable();
    const zonePoints: L.LatLngTuple[] = [];
    for (const { sequence, arrived, zone } of stops) {
      zoneCircle(zone).addTo(map);
      const icon = L.divIcon({
        className: "",
        iconSize: [28, 28],
        iconAnchor: [14, 14],
        html: `<div class="rs-stop-mk status-${zone.type.toLowerCase()} ${
          arrived ? "rs-done" : ""
        }">${sequence}</div>`,
      });
      L.marker([zone.latitude, zone.longitude], { icon })
        .addTo(map)
        .bindTooltip(zone.name);
      zonePoints.push([zone.latitude, zone.longitude]);
    }
    const route = this.points().map(
      (p) => [p.latitude, p.longitude] as L.LatLngTuple,
    );
    if (route.length) {
      L.polyline(route, {
        color: cssColor("--rs-primary"),
        weight: 4.5,
        opacity: 0.9,
        lineCap: "round",
      }).addTo(map);
    } else {
      L.polyline(zonePoints, {
        color: cssColor("--rs-faint"),
        weight: 2.5,
        dashArray: "6 8",
      }).addTo(map);
    }
    for (const a of replay?.alerts ?? []) {
      L.circleMarker([a.latitude, a.longitude], {
        radius: 7,
        color: "#fff",
        weight: 2,
        fillColor: ALERT_COLOR[a.type],
        fillOpacity: 1,
      })
        .addTo(map)
        .bindTooltip(STATUS[a.type].label);
    }
    if (route.length > 1) {
      this.marker = L.circleMarker(route[0], {
        radius: 9,
        color: "#fff",
        weight: 3,
        fillColor: cssColor("--rs-primary"),
        fillOpacity: 1,
      }).addTo(map);
    }
    const all = [...zonePoints, ...route];
    if (all.length) map.fitBounds(L.latLngBounds(all).pad(0.2));
  }
}
