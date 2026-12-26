import { HttpClient } from '@angular/common/http';
import { Service, inject } from '@angular/core';
import { Observable, forkJoin, map, of, switchMap } from 'rxjs';
import { PagedResult, ZoneType } from '../../Models/common-dto';
import { Zone } from '../../Models/fleet-dto';
import { api, toParams } from '../api';

export interface ZoneQuery {
  search: string;
  type: string;
  customerId: string;
}

export interface ZoneBody {
  name: string;
  latitude: number;
  longitude: number;
  radiusMeters: number;
}

@Service()
export class ZoneService {
  private http = inject(HttpClient);

  all(query: Partial<ZoneQuery> = {}): Observable<Zone[]> {
    const page = (n: number) =>
      this.http.get<PagedResult<Zone>>(api('zones'), {
        params: toParams({ ...query, page: n, pageSize: 50 })
      });

    return page(1).pipe(
      switchMap(first =>
        first.totalPages <= 1
          ? of(first.items)
          : forkJoin(
              Array.from(
                { length: first.totalPages - 1 },
                (_, i) => page(i + 2)
              )
            ).pipe(
              map(rest => [first, ...rest].flatMap(r => r.items))
            )
      )
    );
  }

  create(
    type: ZoneType,
    customerId: number,
    body: ZoneBody
  ): Observable<Zone> {
    return type === 'Delivery'
      ? this.http.post<Zone>(
          api(`customers/${customerId}/zones`),
          body
        )
      : this.http.post<Zone>(
          api('zones'),
          { ...body, type }
        );
  }

  update(id: number, body: ZoneBody): Observable<void> {
    return this.http.put<void>(api(`zones/${id}`), body);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(api(`zones/${id}`));
  }
}
