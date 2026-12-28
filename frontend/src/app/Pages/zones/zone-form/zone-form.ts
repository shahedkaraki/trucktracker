import {
  Component,
  ElementRef,
  OnDestroy,
  OnInit,
  afterNextRender,
  computed,
  inject,
  input,
  output,
  signal,
  viewChild
} from '@angular/core';
import * as L from 'leaflet';
import { Observable, finalize } from 'rxjs';
import { apiErrors } from '../../../Core/api';
import { ZONE_COLOR, createMap } from '../../../Core/map';
import { ToastService } from '../../../Core/Services/toast-service';
import { ZoneService } from '../../../Core/Services/zone-service';
import { ZoneType } from '../../../Models/common-dto';
import { Customer, Zone } from '../../../Models/fleet-dto';
import { Icon } from '../../../Shared/Components/icon/icon';
import { Modal } from '../../../Shared/Components/modal/modal';

@Component({
  selector: 'app-zone-form',
  imports: [Icon, Modal],
  templateUrl: './zone-form.html',
  styleUrl: './zone-form.css',
})
export class ZoneForm implements OnInit, OnDestroy {
  private service = inject(ZoneService);
  private toast = inject(ToastService);

  private mapBox = viewChild.required<ElementRef<HTMLElement>>('map');
  private map!: L.Map;
  private circle!: L.Circle;
  private pin!: L.Marker;

  readonly zone = input<Zone | null>(null);
  readonly customers = input<Customer[]>([]);
  // the customer the list is filtered by, preselected for a new zone
  readonly filterCustomer = input(0);
  readonly saved = output<void>();
  readonly closed = output<void>();

  readonly name = signal('');
  readonly type = signal<ZoneType>('Delivery');
  readonly customerId = signal(0);
  readonly radius = signal(200);
  readonly centre = signal<L.LatLngTuple>([31.9539, 35.9106]);
  readonly saving = signal(false);

  readonly centreText = computed(
    () => `${this.centre()[0].toFixed(5)}, ${this.centre()[1].toFixed(5)}`
  );

  readonly nameMissing = signal(false);
  readonly errors = signal<string[]>([]);

  ngOnInit(): void {
    const z = this.zone();

    if (!z) {
      this.customerId.set(this.filterCustomer());
      return;
    }

    this.name.set(z.name);
    this.type.set(z.type);
    this.customerId.set(z.customerId ?? 0);
    this.radius.set(z.radiusMeters);
    this.centre.set([z.latitude, z.longitude]);
  }

  constructor() {
    afterNextRender(() => {
      this.map = createMap(this.mapBox().nativeElement, 13);
      this.map.setView(this.centre(), 13);

      this.circle = L.circle(this.centre(), {
        radius: this.radius(),
        weight: 2,
        fillOpacity: 0.15
      }).addTo(this.map);

      this.pin = L.marker(this.centre());

      this.paint();
      this.pin.addTo(this.map);

      this.map.on('click', (e: L.LeafletMouseEvent) => {
        this.centre.set([e.latlng.lat, e.latlng.lng]);
        this.paint();
      });
    });
  }

  ngOnDestroy(): void {
    this.map?.remove();
  }

  paint(): void {
    const color = ZONE_COLOR[this.type()];
    const dashArray = this.type() === 'Restricted' ? '6 5' : '';

    this.circle.setLatLng(this.centre())
      .setRadius(this.radius())
      .setStyle({
        color,
        fillColor: color,
        dashArray
      });

    this.pin.setLatLng(this.centre()).setIcon(L.divIcon({
      className: '',
      iconSize: [16, 16],
      iconAnchor: [8, 8],
      html: `<div class="rs-zone-pin status-${this.type().toLowerCase()}"></div>`,
    }));
  }

  save(): void {
    if (this.saving()) return;

    const name = this.name().trim();
    this.nameMissing.set(!name);

    const customerId =
      this.customerId() || this.customers()[0]?.id || 0;

    if (!name) {
      this.errors.set(['Name is required.']);
      return;
    }

    if (!this.zone() && this.type() === 'Delivery' && !customerId) {
      this.errors.set(['Choose the customer.']);
      return;
    }

    this.errors.set([]);

    const [latitude, longitude] = this.centre();

    const body = {
      name,
      latitude,
      longitude,
      radiusMeters: this.radius()
    };

    const current = this.zone();

    const request: Observable<unknown> = current
      ? this.service.update(current.id, body)
      : this.service.create(this.type(), customerId, body);

    this.saving.set(true);

    request.pipe(
      finalize(() => this.saving.set(false))
    ).subscribe({
      next: () => this.done(
        current ? 'Zone updated' : 'Zone added',
        name
      ),
      error: e => this.errors.set(apiErrors(e)),
    });
  }

  private removing = false;

  remove(): void {
    if (this.removing) return;
    this.removing = true;

    const current = this.zone()!;

    this.service.delete(current.id).pipe(finalize(() => (this.removing = false))).subscribe({
      next: () => this.done('Zone deleted', current.name, 'warn'),
      error: e => this.toast.show(
        'Cannot delete',
        apiErrors(e)[0],
        'err'
      ),
    });
  }

  private done(
    title: string,
    message: string,
    kind: 'ok' | 'warn' = 'ok'
  ): void {
    this.toast.show(title, message, kind);
    this.saved.emit();
  }
}
