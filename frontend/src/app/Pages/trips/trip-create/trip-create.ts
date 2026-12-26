import { Component, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Subscription } from 'rxjs';
import { LookupService } from '../../../Core/Services/lookup-service';
import { ToastService } from '../../../Core/Services/toast-service';
import { EMPTY_QUERY, TripService } from '../../../Core/Services/trip-service';
import { Zone } from '../../../Models/fleet-dto';
import { EmptyState } from '../../../Shared/Components/empty-state/empty-state';
import { Icon } from '../../../Shared/Components/icon/icon';
import { StatusBadge } from '../../../Shared/Components/status-badge/status-badge';

// the value a datetime-local input expects, in the user's own time
function localInput(time: number): string {
  const d = new Date(time);
  d.setMinutes(d.getMinutes() - d.getTimezoneOffset());
  return d.toISOString().slice(0, 16);
}

@Component({
  selector: 'app-trip-create',
  imports: [ReactiveFormsModule, RouterLink, Icon, StatusBadge, EmptyState],
  templateUrl: './trip-create.html',
  styleUrl: './trip-create.css',
})
export class TripCreate {
  private lookup = inject(LookupService);
  private trips = inject(TripService);
  private toast = inject(ToastService);
  private zonesRequest?: Subscription;
  private dragged: number | null = null;

  readonly customers = toSignal(this.lookup.activeCustomers(), { initialValue: [] });
  readonly warehouses = toSignal(this.lookup.warehouses(), { initialValue: [] });
  readonly deliveryZones = signal<Zone[]>([]);
  readonly stops = signal<Zone[]>([]);
  readonly dragging = signal<number | null>(null);
  readonly over = signal<number | null>(null);
  readonly form = inject(FormBuilder).nonNullable.group({
    customerId: ['', Validators.required],
    customerPhone: ['', [Validators.required, Validators.pattern(/^\+?[0-9 -]{7,20}$/)]],
    customerEmail: ['', [Validators.required, Validators.email]],
    reference: ['', [Validators.required, Validators.maxLength(30)]],
    plannedStart: ['', Validators.required],
    expectedArrival: ['', Validators.required],
  });

  constructor() {
    // as in the template: start in about two hours, arrive three hours later
    const quarter = 15 * 60 * 1000;
    const start = Math.ceil((Date.now() + 8 * quarter) / quarter) * quarter;
    this.form.patchValue({ plannedStart: localInput(start), expectedArrival: localInput(start + 12 * quarter) });

    // suggest the next reference after the highest one (RS-501 gives RS-502)
    this.trips.list({ ...EMPTY_QUERY, sortBy: 'reference', pageSize: 1 }).subscribe((r) => {
      const last = r.items[0]?.reference.match(/^(.*?)(\d+)$/);
      if (last && !this.form.controls.reference.value) {
        this.form.controls.reference.setValue(last[1] + (Number(last[2]) + 1));
      }
    });
  }

  customerChanged(): void {
    const id = Number(this.form.controls.customerId.value);
    const customer = this.customers().find((c) => c.id === id);
    this.form.patchValue({ customerPhone: customer?.phone ?? '', customerEmail: customer?.email ?? '' });
    // delivery zones of the previous customer are not allowed any more
    this.stops.update((list) => list.filter((z) => z.type !== 'Delivery' || z.customerId === id));
    this.deliveryZones.set([]);
    // a slower answer for the previous customer must not arrive after this one
    this.zonesRequest?.unsubscribe();
    if (customer) {
      this.zonesRequest = this.lookup.customerZones(id).subscribe((zones) => this.deliveryZones.set(zones));
    }
  }

  add(select: HTMLSelectElement): void {
    const id = Number(select.value);
    const zone = [...this.deliveryZones(), ...this.warehouses()].find((z) => z.id === id);
    if (!zone) return;
    if (this.stops().at(-1)?.id === id) {
      this.toast.show('Same zone twice in a row', 'Pick a different zone.', 'warn');
      return;
    }
    this.stops.update((list) => [...list, zone]);
    select.value = '';
  }

  remove(index: number): void {
    this.stops.update((list) => list.filter((_, i) => i !== index));
  }

  move(from: number, to: number): void {
    const list = [...this.stops()];
    if (to < 0 || to >= list.length || from === to) return;
    const [zone] = list.splice(from, 1);
    list.splice(to, 0, zone);
    this.stops.set(list);
  }

  dragStart(index: number): void {
    this.dragged = index;
    this.dragging.set(index);
  }

  dragOver(event: DragEvent, index: number): void {
    event.preventDefault(); // without this the browser does not allow the drop
    this.over.set(index);
  }

  drop(event: DragEvent, index: number): void {
    event.preventDefault();
    this.over.set(null);
    if (this.dragged !== null) this.move(this.dragged, index);
    this.dragged = null;
  }

  dragEnd(): void {
    this.dragging.set(null);
    this.over.set(null);
  }
}
