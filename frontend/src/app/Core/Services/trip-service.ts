import { HttpClient } from '@angular/common/http';
import { Service, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { PagedResult } from '../../Models/common-dto';
import { CreateTripRequest, Trip, TripListItem } from '../../Models/trip-dto';
import { api, toParams } from '../api';

export interface TripQuery {
  page: number;
  pageSize: number;
  search: string;
  status: string;
  customerId: string;
  driverId: string;
  truckId: string;
  from: string;
  to: string;
  sortBy: 'plannedStart' | 'reference' | 'customer';
  desc: boolean;
}

// no filters, newest first
export const EMPTY_QUERY: TripQuery = {
  page: 1, pageSize: 10, search: '', status: '', customerId: '', driverId: '', truckId: '',
  from: '', to: '', sortBy: 'plannedStart', desc: true,
};

@Service()
export class TripService {
  private http = inject(HttpClient);

  list(query: TripQuery): Observable<PagedResult<TripListItem>> {
    return this.http.get<PagedResult<TripListItem>>(api('trips'), { params: toParams(query) });
  }

  create(request: CreateTripRequest): Observable<Trip> {
    return this.http.post<Trip>(api('trips'), request);
  }
}
