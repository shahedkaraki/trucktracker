import {
  Component,
  ElementRef,
  OnDestroy,
  OnInit,
  afterNextRender,
  computed,
  inject,
  input,
  signal,
  viewChild
} from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import * as L from 'leaflet';
import { Subject, debounceTime } from 'rxjs';
import { createMap, zoneCircle } from '../../Core/map';
import { LookupService } from '../../Core/Services/lookup-service';
import { ZoneQuery, ZoneService } from '../../Core/Services/zone-service';
import { Zone } from '../../Models/fleet-dto';
import { EmptyState } from '../../Shared/Components/empty-state/empty-state';
import { Icon } from '../../Shared/Components/icon/icon';
import { STATUS, StatusBadge } from '../../Shared/Components/status-badge/status-badge';
import { ZoneForm } from './zone-form/zone-form';

@Component({
  selector: 'app-zones',
  imports: [Icon, EmptyState, StatusBadge, ZoneForm],
  templateUrl: './zones.html',
  styleUrl: './zones.css',
})
export class Zones implements OnInit, OnDestroy {
  private service = inject(ZoneService);

  private mapBox = viewChild.required<ElementRef<HTMLElement>>('map');
  private map!: L.Map;
  private layer = L.layerGroup();
  private circles = new Map<number, L.Circle>();
  private fitted = false;

  readonly customer = input<string>();
  readonly customers = toSignal(
    inject(LookupService).allCustomers(),
    { initialValue: [] }
  );

  readonly query = signal<ZoneQuery>({
    search: '',
    type: '',
    customerId: ''
  });

  readonly zones = signal<Zone[] | null>(null);
  readonly allZones = signal<Zone[]>([]);

  readonly counts = computed(() => ({
    Delivery: this.allZones().filter(z => z.type === 'Delivery').length,
    Warehouse: this.allZones().filter(z => z.type === 'Warehouse').length,
    Restricted: this.allZones().filter(z => z.type === 'Restricted').length,
  }));

  readonly formOpen = signal(false);
  readonly selected = signal<Zone | null>(null);
  readonly search$ = new Subject<string>();
  readonly icons = STATUS;

  constructor() {
    this.search$
      .pipe(
        debounceTime(300),
        takeUntilDestroyed()
      )
      .subscribe(search => this.change({ search }));

    afterNextRender(() => {
      this.map = createMap(this.mapBox().nativeElement);
      this.layer.addTo(this.map);
      this.draw();
    });
  }

  ngOnInit(): void {
    this.change({ customerId: this.customer() ?? '' });
    this.loadMap();
  }

  ngOnDestroy(): void {
    this.map?.remove();
  }

  change(part: Partial<ZoneQuery>): void {
    this.query.update(q => ({ ...q, ...part }));
    this.load();
  }

  focus(zone: Zone): void {
    this.map.flyTo(
      [zone.latitude, zone.longitude],
      14,
      { duration: 0.7 }
    );

    this.circles.get(zone.id)?.openTooltip();
  }

  edit(zone: Zone | null): void {
    this.selected.set(zone);
    this.formOpen.set(true);
  }

  saved(): void {
    this.formOpen.set(false);
    this.load();
    this.loadMap();
  }

  private load(): void {
    this.service.all(this.query()).subscribe(zones => {
      this.zones.set(zones);
    });
  }

  private loadMap(): void {
    this.service.all().subscribe(zones => {
      this.allZones.set(zones);
      this.draw();
    });
  }

  private draw(): void {
    if (!this.map) return;

    this.layer.clearLayers();
    this.circles.clear();

    for (const z of this.allZones()) {
      const restricted = z.type === 'Restricted';

      const circle = zoneCircle(z)
        .setStyle({
          weight: restricted ? 2 : 1.5,
          opacity: 0.9,
          fillOpacity: restricted ? 0.16 : 0.08
        })
        .bindTooltip(
          restricted ? `${z.name} · Restricted` : z.name,
          { direction: 'top', sticky: true }
        );

      const pin = L.marker(
        [z.latitude, z.longitude],
        {
          icon: L.divIcon({
            className: '',
            iconSize: [16, 16],
            iconAnchor: [8, 8],
            html: `<div class="rs-zone-pin status-${z.type.toLowerCase()}"></div>`,
          }),
        }
      ).on('click', () => this.edit(z));

      this.circles.set(z.id, circle);
      this.layer.addLayer(circle).addLayer(pin);
    }

    if (!this.fitted && this.allZones().length) {
      this.fitted = true;

      this.map.fitBounds(
        L.latLngBounds(
          this.allZones().map(
            (z): L.LatLngTuple => [z.latitude, z.longitude]
          )
        ).pad(0.1)
      );
    }
  }
}
