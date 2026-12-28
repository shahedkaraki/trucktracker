import { HttpClient } from '@angular/common/http';
import { Service, inject } from '@angular/core';
import { Observable, forkJoin, map } from 'rxjs';
import { Zone } from '../../Models/fleet-dto';
import { TripDetails, TripReplay } from '../../Models/trip-dto';
import { api } from '../api';
import { LookupService } from './lookup-service';
export interface ReplayStop {
sequence: number;
arrived: boolean;
zone: Zone;
}
@Service()
export class ReplayService {
private http = inject(HttpClient);
private lookup = inject(LookupService);
get(tripId: number): Observable<TripReplay> {
return this.http.get<TripReplay>(api(`trips/${tripId}/replay`));
}
stops(tripId: number): Observable<ReplayStop[]> {
return forkJoin({
details: this.http.get<TripDetails>(api(`trips/${tripId}/details`)),
zones: this.lookup.zones(),
}).pipe(
map(({ details, zones }) => details.trip.stops.flatMap((s) => {
const zone = zones.find((z) => z.id === s.zoneId);
return zone ? [{ sequence: s.sequence, arrived: !!s.arrivedAt, zone }] : [];
})),
);
}
}

