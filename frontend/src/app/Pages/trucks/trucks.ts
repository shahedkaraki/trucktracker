import { Component, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Observable, Subject, debounceTime, finalize, forkJoin, map, of, switchMap, tap } from 'rxjs'; 
import { apiErrors, mediaUrl } from '../../Core/api';
import { ToastService } from '../../Core/Services/toast-service';
import { TruckQuery, TruckService } from '../../Core/Services/truck-service';
import { PagedResult, TruckStatus } from '../../Models/common-dto';
import { Truck } from '../../Models/fleet-dto';
import { TripListItem } from '../../Models/trip-dto';
import { EmptyState } from '../../Shared/Components/empty-state/empty-state';
import { Icon } from '../../Shared/Components/icon/icon';
import { Modal } from '../../Shared/Components/modal/modal';
import { Pager } from '../../Shared/Components/pager/pager';
import { StatusBadge } from '../../Shared/Components/status-badge/status-badge';

@Component({
  selector: 'app-trucks',
  imports: [ReactiveFormsModule, RouterLink, Icon, Modal, Pager, EmptyState, StatusBadge],
  templateUrl: './trucks.html',
  styleUrl: './trucks.css',
})
export class Trucks {
  private service = inject(TruckService);
  private toast = inject(ToastService);

  readonly mediaUrl = mediaUrl;

  readonly query = signal<TruckQuery>({
    page: 1,
    pageSize: 10,
    search: '',
    status: '',
    sortBy: 'plate',
    desc: false,
  });

  readonly result = signal<PagedResult<Truck> | null>(null);
  readonly counts = signal({
    all: 0,
    available: 0,
    onTrip: 0,
    maintenance: 0,
  });

  readonly trips = signal<TripListItem[]>([]);
  readonly open = signal(false);
  readonly editing = signal<Truck | null>(null);
  readonly photo = signal<File | null>(null);
  readonly preview = signal('');
  readonly errors = signal<string[]>([]);
  readonly checked = signal(false);
  readonly saving = signal(false);
  readonly search$ = new Subject<string>();

  readonly form = inject(FormBuilder).nonNullable.group({
    plateNumber: ['', [Validators.required, Validators.maxLength(20)]],
    model: ['', [Validators.required, Validators.maxLength(100)]],
    capacityTons: [
      null as number | null,
      [Validators.required, Validators.min(0.1), Validators.max(100)],
    ],
    status: ['Available' as TruckStatus],
  });

  constructor() {
    this.search$
      .pipe(debounceTime(300), takeUntilDestroyed())
      .subscribe(search => this.change({ search }));

    this.refresh();
  }

  change(part: Partial<TruckQuery>): void {
    this.query.update(q => ({ ...q, page: 1, ...part }));
    this.load();
  }

  goTo(page: number): void {
    this.change({ page });
  }

  sort(value: string): void {
    const [sortBy, direction] = value.split(':');

    this.change({
      sortBy: sortBy as TruckQuery['sortBy'],
      desc: direction === 'desc',
    });
  }

  plate(number: string): string {
    return number.replace('JO-', '');
  }

  picture(truck: Truck): string {
    return `assets/img/trucks/truck-${((truck.id - 1) % 8) + 1}.svg`;
  }

  currentTrip(truck: Truck): TripListItem | undefined {
    return this.trips().find(t => t.truckPlate === truck.plateNumber);
  }

  edit(truck: Truck | null): void {
    this.editing.set(truck);
    this.photo.set(null);
    this.preview.set(mediaUrl(truck?.photoUrl ?? null));
    this.errors.set([]);
    this.checked.set(false);

    this.form.reset(
      truck ?? {
        plateNumber: 'JO-',
        model: '',
        capacityTons: null,
        status: 'Available',
      },
    );

    this.form.enable();

    if (!truck) {
      this.form.controls.status.disable();
    }

    if (truck?.status === 'OnTrip') {
      this.form.disable();
      this.errors.set([
        'This truck is on a trip. Its status changes when the trip is closed.',
      ]);
    }

    this.open.set(true);
  }

  choosePhoto(input: HTMLInputElement): void {
    const file = input.files?.[0];

    if (!file) return;

    if (!/\.(jpe?g|png|webp)$/i.test(file.name) || file.size > 2 * 1024 * 1024) {
      this.toast.show(
        'Photo not accepted',
        'Use a JPG, PNG or WEBP image up to 2 MB.',
        'err',
      );

      input.value = '';
      return;
    }

    this.photo.set(file);
    this.preview.set(URL.createObjectURL(file));
  }

  save(): void {
    if (this.saving()) return;
    const c = this.form.controls;
    const errors: string[] = [];

    if (
      c.plateNumber.invalid ||
      c.plateNumber.value.trim().toUpperCase() === 'JO-'
    ) {
      errors.push('Plate number is required (up to 20 characters).');
    }

    if (c.model.invalid) {
      errors.push('Model is required.');
    }

    if (c.capacityTons.invalid) {
      errors.push('Capacity must be more than 0 and at most 100 tonnes.');
    }

    this.checked.set(true);
    this.errors.set(errors);

    if (errors.length) return;

    const raw = this.form.getRawValue();

    const value = {
      ...raw,
      capacityTons: raw.capacityTons!,
    };

    const current = this.editing();

    this.saving.set(true);

    const saved$: Observable<number> = current
      ? this.service.update(current.id, value).pipe(map(() => current.id))
      : this.service.create(value).pipe(
        tap(truck => this.editing.set(truck)),
        map(truck => truck.id),
      );

    const file = this.photo();

    saved$
      .pipe(
        switchMap(id =>
          file ? this.service.uploadPhoto(id, file) : of(null),
        ),
        finalize(() => this.saving.set(false)),

      )
      .subscribe({
        next: () =>
          this.finish(
            current ? 'Truck updated' : 'Truck added',
            value.plateNumber.toUpperCase(),
          ),
        error: e => {
          this.errors.set(apiErrors(e));
          this.refresh();
        },
      });
  }

  private removing = false;

  remove(): void {
    if (this.removing) return;
    this.removing = true;

    const current = this.editing()!;

    this.service.delete(current.id).pipe(finalize(() => (this.removing = false))).subscribe({
      next: () => this.finish('Truck deleted', current.plateNumber, 'warn'),
      error: e => this.toast.show('Cannot delete', apiErrors(e)[0], 'err'),
    });
  }

  private finish(
    title: string,
    message: string,
    kind: 'ok' | 'warn' = 'ok',
  ): void {
    this.open.set(false);
    this.toast.show(title, message, kind);
    this.refresh();
  }

  private refresh(): void {
    this.load();

    forkJoin({
      all: this.service.count(''),
      available: this.service.count('Available'),
      onTrip: this.service.count('OnTrip'),
      maintenance: this.service.count('Maintenance'),
    }).subscribe(c => this.counts.set(c));

    this.service.activeTrips().subscribe(t => this.trips.set(t));
  }

  private load(): void {
    this.service.list(this.query()).subscribe(r => this.result.set(r));
  }
}
