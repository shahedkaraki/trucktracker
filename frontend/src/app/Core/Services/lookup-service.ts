import { HttpClient } from '@angular/common/http';
import { Service, inject } from '@angular/core';
import { Observable, catchError, map, of } from 'rxjs';
import { PagedResult } from '../../Models/common-dto';
import { Customer, DriverOption, Truck, Zone } from '../../Models/fleet-dto';
import { api } from '../api';

@Service()
export class LookupService {
  private http = inject(HttpClient);

  activeCustomers(): Observable<Customer[]> {
    return this.http
      .get<PagedResult<Customer>>(api('customers?isActive=true&pageSize=50'))
      .pipe(map((r) => r.items));
  }

  allCustomers(): Observable<Customer[]> {
    return this.http.get<PagedResult<Customer>>(api('customers?pageSize=50')).pipe(map((r) => r.items));
  }

  customerZones(customerId: number): Observable<Zone[]> {
    return this.http.get<Zone[]>(api(`customers/${customerId}/zones`));
  }

  warehouses(): Observable<Zone[]> {
    return this.http.get<PagedResult<Zone>>(api('zones?type=Warehouse&pageSize=50')).pipe(map((r) => r.items));
  }

  zones(): Observable<Zone[]> {
    return this.http.get<PagedResult<Zone>>(api('zones?pageSize=50')).pipe(map((r) => r.items));
  }

  trucks(): Observable<Truck[]> {
    return this.http.get<PagedResult<Truck>>(api('trucks?pageSize=50')).pipe(map((r) => r.items));
  }

  // GET /api/drivers is added by Lina. Until it is merged the list is simply empty.
  drivers(): Observable<DriverOption[]> {
    return this.http.get<DriverOption[]>(api('drivers')).pipe(catchError(() => of([])));
  }
}
