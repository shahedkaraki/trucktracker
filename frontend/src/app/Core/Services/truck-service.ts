import { HttpClient } from '@angular/common/http';
import { Service, inject } from '@angular/core';
import { Observable, forkJoin, map } from 'rxjs';
import { PagedResult, TruckStatus } from '../../Models/common-dto';
import { Truck } from '../../Models/fleet-dto';
import { TripListItem } from '../../Models/trip-dto';
import { api, toParams } from '../api';

export interface TruckQuery {
  page: number;
  pageSize: number;
  search: string;
  status: string;
  sortBy: 'plate' | 'model' | 'capacity';
  desc: boolean;
}

export interface TruckForm {
  plateNumber: string;
  model: string;
  capacityTons: number;
  status: TruckStatus;
}

@Service()
export class TruckService {
  private http = inject(HttpClient);

  list(query: TruckQuery): Observable<PagedResult<Truck>> {
    return this.http.get<PagedResult<Truck>>(api('trucks'), {
      params: toParams(query),
    });
  }

  count(status: TruckStatus | ''): Observable<number> {
    return this.http
      .get<PagedResult<Truck>>(api('trucks'), {
        params: toParams({ status, pageSize: 1 }),
      })
      .pipe(map(r => r.totalCount));
  }

  activeTrips(): Observable<TripListItem[]> {
    const byStatus = (status: string) =>
      this.http.get<PagedResult<TripListItem>>(api('trips'), {
        params: toParams({ status, pageSize: 50 }),
      });

    return forkJoin([
      byStatus('Dispatched'),
      byStatus('InTransit'),
      byStatus('Delivered'),
    ]).pipe(map(pages => pages.flatMap(p => p.items)));
  }

  create(body: TruckForm): Observable<Truck> {
    return this.http.post<Truck>(api('trucks'), body);
  }

  update(id: number, body: TruckForm): Observable<void> {
    return this.http.put<void>(api(`trucks/${id}`), body);
  }

  uploadPhoto(id: number, file: File): Observable<unknown> {
    const data = new FormData();
    data.append('photo', file);
    return this.http.post(api(`trucks/${id}/photo`), data);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(api(`trucks/${id}`));
  }
}
