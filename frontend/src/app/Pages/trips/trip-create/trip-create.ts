import { Component, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { LookupService } from '../../../Core/Services/lookup-service';
import { EMPTY_QUERY, TripService } from '../../../Core/Services/trip-service';
import { Icon } from '../../../Shared/Components/icon/icon';

// the value a datetime-local input expects, in the user's own time
function localInput(time: number): string {
  const d = new Date(time);
  d.setMinutes(d.getMinutes() - d.getTimezoneOffset());
  return d.toISOString().slice(0, 16);
}

@Component({
  selector: 'app-trip-create',
  imports: [ReactiveFormsModule, RouterLink, Icon],
  templateUrl: './trip-create.html',
  styleUrl: './trip-create.css',
})
export class TripCreate {
  private lookup = inject(LookupService);
  private trips = inject(TripService);

  readonly customers = toSignal(this.lookup.activeCustomers(), { initialValue: [] });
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
  }
}
