import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, map, shareReplay } from 'rxjs';
import { PagedResult } from '../../Models/common-dto';
import { TripListItem } from '../../Models/trip-dto';
import { api, toParams } from '../api';

@Injectable({ providedIn: 'root' })
export class AlertTripService {
    private http = inject(HttpClient);
    private cache = new Map<string, Observable<TripListItem | undefined>>();

    get(reference: string): Observable<TripListItem | undefined> {
        let trip = this.cache.get(reference);
        if (!trip) {
            trip = this.http
                .get<PagedResult<TripListItem>>(api('trips'), { params: toParams({ search: reference, pageSize: 50 }) })
                .pipe(
                    map((r) => r.items.find((t) => t.reference === reference)),
                    shareReplay(1),
                );
            this.cache.set(reference, trip);
        }
        return trip;
    }
}