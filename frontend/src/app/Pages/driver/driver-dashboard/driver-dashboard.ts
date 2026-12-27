import { DatePipe, DecimalPipe } from '@angular/common';
import { Component, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { catchError, of } from 'rxjs';
import { DriverDashboardService } from '../../../Core/Services/driver-dashboard-service';
import { Icon } from '../../../Shared/Components/icon/icon';

@Component({
  selector: 'app-driver-dashboard',
  imports: [DatePipe, DecimalPipe, Icon],
  templateUrl: './driver-dashboard.html',
  styleUrl: './driver-dashboard.css',
})
export class DriverDashboardPage {
  readonly today = new Date();

  readonly data = toSignal(
    inject(DriverDashboardService)
      .get()
      .pipe(catchError(() => of(undefined))),
  );
}

