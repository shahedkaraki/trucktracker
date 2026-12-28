import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, forkJoin, from as fromList, map, mergeMap, of, switchMap, toArray } from 'rxjs';
import { PagedResult } from '../../Models/common-dto';
import { RoutePoint, TripDetails, TripListItem } from '../../Models/trip-dto';
import { api, toParams } from '../api';

export interface ReportRow extends TripListItem {
    startedAt: string | null;
    deliveredAt: string | null;
    distanceKm: number;
    alertCount: number;
}

const MAX_PAGES = 4; // the preview shows up to 200 trips; the exported file has them all

@Injectable({ providedIn: 'root' })
export class ReportService {
    private http = inject(HttpClient);

    preview(from: string, to: string): Observable<{ rows: ReportRow[]; total: number }> {
        return this.page(from, to, 1).pipe(
            switchMap((first) => {
                const others = Array.from(
                    { length: Math.max(0, Math.min(first.totalPages, MAX_PAGES) - 1) },
                    (_, i) => this.page(from, to, i + 2),
                );
                return (others.length ? forkJoin(others) : of([])).pipe(
                    switchMap((rest) =>
                        fromList([first, ...rest].flatMap((p) => p.items)).pipe(
                            mergeMap((trip) => this.row(trip), 4), // four requests at a time
                            toArray(),
                            map((rows) => ({
                                rows: rows.sort((a, b) => a.plannedStart.localeCompare(b.plannedStart)),
                                total: first.totalCount,
                            })),
                        ),
                    ),
                );
            }),
        );
    }

    download(from: string, to: string, format: 'excel' | 'pdf'): Observable<Blob> {
        return this.http.get(api('reports/trips'), {
            params: toParams({ from, to, format }),
            responseType: 'blob',
        });
    }

    private page(from: string, to: string, page: number): Observable<PagedResult<TripListItem>> {
        return this.http.get<PagedResult<TripListItem>>(api('trips'), {
            params: toParams({ from, to, page, pageSize: 50, sortBy: 'plannedStart', desc: false }),
        });
    }

    private row(trip: TripListItem): Observable<ReportRow> {
        return this.http.get<TripDetails>(api(`trips/${trip.id}`)).pipe(
            map((d) => ({
                ...trip,
                startedAt: d.startedAt,
                deliveredAt: d.deliveredAt,
                distanceKm: Math.round(length(d.route) * 10) / 10,
                alertCount: d.alerts.length,
            })),
        );
    }
}

// kilometres along the route (haversine formula)
function length(route: RoutePoint[]): number {
    const rad = (degrees: number) => (degrees * Math.PI) / 180;
    return route.slice(1).reduce((sum, b, i) => {
        const a = route[i];
        const h =
            Math.sin(rad(b.latitude - a.latitude) / 2) ** 2 +
            Math.cos(rad(a.latitude)) *
            Math.cos(rad(b.latitude)) *
            Math.sin(rad(b.longitude - a.longitude) / 2) ** 2;
        return sum + 12742 * Math.asin(Math.sqrt(h));
    }, 0);
}