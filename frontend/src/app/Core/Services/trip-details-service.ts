import { HttpClient } from '@angular/common/http';
import { Service, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Trip, TripDetails } from '../../Models/trip-dto';
import { api } from '../api';

@Service()
export class TripDetailsService {
  private http = inject(HttpClient);

  details(id: number): Observable<TripDetails> {
    return this.http.get<TripDetails>(api(`trips/${id}/details`));
  }

  assign(id: number, truckId: number, driverId: number): Observable<Trip> {
    return this.http.put<Trip>(api(`trips/${id}/assign`), { truckId, driverId });
  }

  dispatch(id: number): Observable<Trip> {
    return this.http.post<Trip>(api(`trips/${id}/dispatch`), {});
  }

  close(id: number): Observable<Trip> {
    return this.http.post<Trip>(api(`trips/${id}/close`), {});
  }

  cancel(id: number, reason: string): Observable<Trip> {
    return this.http.post<Trip>(api(`trips/${id}/cancel`), { reason });
  }
}
