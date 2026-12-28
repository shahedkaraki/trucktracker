import { HttpClient } from '@angular/common/http';
import { Service, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { PublicTracking } from '../../Models/live-dto';
import { api } from '../api';

@Service()
export class TrackingService {
    private http = inject(HttpClient);

    get(token: string): Observable<PublicTracking> {
        return this.http.get<PublicTracking>(api(`track/${encodeURIComponent(token)}`));
    }
}