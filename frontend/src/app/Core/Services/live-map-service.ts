import { HttpClient } from '@angular/common/http';
import { Service, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { LiveTruck } from '../../Models/live-dto';
import { api } from '../api';

@Service()
export class LiveMapService {
    private http = inject(HttpClient);

    trucks(): Observable<LiveTruck[]> {
        return this.http.get<LiveTruck[]>(api('live-map'));
    }
}