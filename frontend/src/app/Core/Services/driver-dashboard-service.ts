import { HttpClient } from '@angular/common/http';
import { Service, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { DriverDashboard } from '../../Models/dashboard-dto';
import { api } from '../api';

@Service()
export class DriverDashboardService {
  private http = inject(HttpClient);

  get(): Observable<DriverDashboard> {
    return this.http.get<DriverDashboard>(api('dashboard/driver'));
  }
}
