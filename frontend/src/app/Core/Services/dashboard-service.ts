import { HttpClient } from '@angular/common/http';
import { Service, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { PagedResult } from '../../Models/common-dto';
import { AlertTypeCount, DailyCount, Kpis } from '../../Models/dashboard-dto';
import { LiveTruck } from '../../Models/live-dto';
import { TripListItem } from '../../Models/trip-dto';
import { api } from '../api';

@Service()
export class DashboardService {
  private http = inject(HttpClient);

  kpis(): Observable<Kpis> {
    return this.http.get<Kpis>(api('dashboard/kpis'));
  }

  tripsCompleted(): Observable<DailyCount[]> {
    return this.http.get<DailyCount[]>(api('dashboard/trips-completed'));
  }

  alertsByType(): Observable<AlertTypeCount[]> {
    return this.http.get<AlertTypeCount[]>(api('dashboard/alerts-by-type'));
  }

  onTheRoad(): Observable<LiveTruck[]> {
    return this.http.get<LiveTruck[]>(api('live-map'));
  }

  tripsInTransit(): Observable<TripListItem[]> {
    return this.http
      .get<PagedResult<TripListItem>>(api('trips?status=InTransit&pageSize=50'))
      .pipe(map(r => r.items));
  }

  fleetSize(): Observable<number> {
    return this.http
      .get<PagedResult<unknown>>(api('trucks?pageSize=1'))
      .pipe(map(r => r.totalCount));
  }
}
