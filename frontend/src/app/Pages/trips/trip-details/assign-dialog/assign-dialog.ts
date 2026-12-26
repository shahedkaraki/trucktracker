import { Component, OnInit, computed, inject, input, output, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { finalize, forkJoin } from 'rxjs';
import { apiErrors, mediaUrl } from '../../../../Core/api';
import { LookupService } from '../../../../Core/Services/lookup-service';
import { ToastService } from '../../../../Core/Services/toast-service';
import { TripDetailsService } from '../../../../Core/Services/trip-details-service';
import { EMPTY_QUERY, TripService } from '../../../../Core/Services/trip-service';
import { Truck } from '../../../../Models/fleet-dto';
import { Trip, TripListItem } from '../../../../Models/trip-dto';
import { Icon } from '../../../../Shared/Components/icon/icon';
import { STATUS, StatusBadge } from '../../../../Shared/Components/status-badge/status-badge';
import { TripDatePipe } from '../../trip-date-pipe';

@Component({
  selector: 'app-assign-dialog',
  imports: [Icon, StatusBadge, TripDatePipe],
  templateUrl: './assign-dialog.html',
  styleUrl: './assign-dialog.css',
  host: { '(document:keydown.escape)': 'closed.emit()' },
})
export class AssignDialog implements OnInit {
  private lookup = inject(LookupService);
  private service = inject(TripDetailsService);
  private tripService = inject(TripService);
  private toast = inject(ToastService);

  readonly trip = input.required<Trip>();
  readonly saved = output<string>(); // "plate · driver name"
  readonly closed = output<void>();

  private trucks = toSignal(this.lookup.trucks(), { initialValue: [] });
  private drivers = toSignal(this.lookup.drivers(), { initialValue: [] });
  private active = signal<TripListItem[]>([]);
  readonly truckId = signal(0);
  readonly driverId = signal(0);
  readonly error = signal('');
  readonly saving = signal(false);
  readonly mediaUrl = mediaUrl;

  // why a row cannot be chosen; '' means it can
  readonly truckRows = computed(() =>
    this.trucks().map((truck) => ({ truck, why: this.truckProblem(truck) })),
  );
  readonly driverRows = computed(() =>
    this.drivers().map((driver) => {
      const words = driver.fullName.split(/[\s-]+/).filter(Boolean);
      let hue = 0;
      for (const c of driver.fullName) hue = (hue * 31 + c.charCodeAt(0)) % 360;
      return {
        driver,
        why: this.busy((t) => t.driverName === driver.fullName),
        initials: words.map((w) => w[0]).slice(0, 2).join(''),
        color: `hsl(${hue} 32% 38%)`,
      };
    }),
  );

  ngOnInit(): void {
    this.truckId.set(this.trip().truckId ?? 0);
    this.driverId.set(this.trip().driverId ?? 0);
    forkJoin([
      this.tripService.list({ ...EMPTY_QUERY, status: 'Dispatched', pageSize: 50 }),
      this.tripService.list({ ...EMPTY_QUERY, status: 'InTransit', pageSize: 50 }),
    ]).subscribe(([a, b]) => this.active.set([...a.items, ...b.items]));
  }

  // returns nothing on purpose: a template expression that gives false cancels the click,
  // and then the radio buttons inside the window cannot be selected
  backdropClick(event: MouseEvent): void {
    if (event.target === event.currentTarget) this.closed.emit();
  }

  save(): void {
    if (this.saving()) return;
    if (!this.truckId() || !this.driverId()) {
      this.toast.show('Pick both a truck and a driver', '', 'warn');
      return;
    }
    this.saving.set(true);
    this.service
      .assign(this.trip().id, this.truckId(), this.driverId())
      .pipe(finalize(() => this.saving.set(false)))
      .subscribe({
        next: () => {
          const truck = this.trucks().find((t) => t.id === this.truckId());
          const driver = this.drivers().find((d) => d.id === this.driverId());
          this.saved.emit(`${truck?.plateNumber} · ${driver?.fullName}`);
        },
        error: (e) => this.error.set(apiErrors(e)[0]),
      });
  }

  private busy(match: (t: TripListItem) => boolean): string {
    const other = this.active().find((t) => t.id !== this.trip().id && match(t));
    return other ? `On ${other.reference} (${STATUS[other.status].label})` : '';
  }

  private truckProblem(truck: Truck): string {
    if (truck.status === 'Maintenance') return 'In maintenance';
    return this.busy((t) => t.truckPlate === truck.plateNumber) || (truck.status !== 'Available' ? 'Not available' : '');
  }
}
