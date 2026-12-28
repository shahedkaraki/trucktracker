
import { HttpClient } from '@angular/common/http';
import { Service, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { PagedResult } from '../../Models/common-dto';
import { AuditLog } from '../../Models/user-dto';
import { api, toParams } from '../api';

export interface AuditQuery {
  page: number;
  pageSize: number;
  userId: string;
  action: string;
  from: string;
  to: string;
}

@Service()
export class AuditService {
  private http = inject(HttpClient);

  list(query: AuditQuery): Observable<PagedResult<AuditLog>> {
    return this.http.get<PagedResult<AuditLog>>(api('audit-logs'), {
      params: toParams(query),
    });
  }
}
