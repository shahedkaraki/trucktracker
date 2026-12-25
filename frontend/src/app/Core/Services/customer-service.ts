import { HttpClient } from '@angular/common/http';
import { Service, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { PagedResult } from '../../Models/common-dto';
import { Customer } from '../../Models/fleet-dto';
import { api, toParams } from '../api';

export interface CustomerQuery {
  page: number;
  pageSize: number;
  search: string;
  isActive: string;
  desc: boolean;
}

@Service()
export class CustomerService {

  private http = inject(HttpClient);

  list(query: CustomerQuery): Observable<PagedResult<Customer>> {
    return this.http.get<PagedResult<Customer>>(api('customers'), {
      params: toParams(query)
    });
  }

  create(body: Pick<Customer, 'name' | 'phone' | 'email'>): Observable<Customer> {
    return this.http.post<Customer>(api('customers'), body);
  }

  update(id: number, body: Omit<Customer, 'id'>): Observable<void> {
    return this.http.put<void>(api(`customers/${id}`), body);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(api(`customers/${id}`));
  }
}
