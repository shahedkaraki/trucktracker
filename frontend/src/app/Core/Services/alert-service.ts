import { HttpClient } from '@angular/common/http';
import { Service, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Alert } from '../../Models/alert-dto';
import { PagedResult } from '../../Models/common-dto';
import { api, toParams } from '../api';

@Service()
export class AlertService {
  private http = inject(HttpClient);

  list(query: { status?: string; type?: string; page?: number; pageSize?: number }): Observable<PagedResult<Alert>> {
    return this.http.get<PagedResult<Alert>>(api('alerts'), { params: toParams(query) });
  }

  acknowledge(id: number): Observable<void> {
    return this.http.post<void>(api(`alerts/${id}/acknowledge`), {});
  }

  resolve(id: number, note: string): Observable<void> {
    return this.http.post<void>(api(`alerts/${id}/resolve`), { note });
  }
}
