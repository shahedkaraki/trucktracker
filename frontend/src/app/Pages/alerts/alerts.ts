import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { finalize, forkJoin, map } from 'rxjs';
import { apiErrors } from '../../Core/api';
import { AlertService } from '../../Core/Services/alert-service';
import { AlertTripService } from '../../Core/Services/alert-trip-service';
import { AuthService } from '../../Core/Services/auth-service';
import { LiveService } from '../../Core/Services/live-service';
import { ToastService } from '../../Core/Services/toast-service';
import { Alert } from '../../Models/alert-dto';
import { PagedResult } from '../../Models/common-dto';
import { TripListItem } from '../../Models/trip-dto';
import { EmptyState } from '../../Shared/Components/empty-state/empty-state';
import { Icon } from '../../Shared/Components/icon/icon';
import { Pager } from '../../Shared/Components/pager/pager';
import { STATUS, StatusBadge } from '../../Shared/Components/status-badge/status-badge';
import { AgoPipe } from '../../Shared/Pipes/ago-pipe';
import { fmtDT } from '../../Shared/rs-view';
import { AlertResolve } from './alert-resolve/alert-resolve';

@Component({
    selector: 'app-alerts',
    imports: [RouterLink, Icon, StatusBadge, Pager, EmptyState, AlertResolve, AgoPipe],
    templateUrl: './alerts.html',
    styleUrl: './alerts.css',
})
export class Alerts {
    private service = inject(AlertService);
    private tripInfo = inject(AlertTripService);
    private auth = inject(AuthService);
    private toast = inject(ToastService);
    readonly live = inject(LiveService);

    readonly tabs = [
        { value: 'Open', label: 'Open' },
        { value: 'Acknowledged', label: 'Acknowledged' },
        { value: 'Resolved', label: 'Resolved' },
        { value: '', label: 'All' },
    ];

    readonly types = STATUS;
    readonly fmtDT = fmtDT;
    readonly query = signal<{ page: number; pageSize: number; status: string; type: string }>({
        page: 1,
        pageSize: 10,
        status: 'Open',
        type: '',
    });
    readonly result = signal<PagedResult<Alert> | null>(null);
    readonly counts = signal<Record<string, number>>({});
    readonly trips = signal<Record<string, TripListItem | undefined>>({});
    readonly resolving = signal<Alert | null>(null);
    readonly saving = signal(false);

    constructor() {
        this.load();
        this.live.alerts.pipe(takeUntilDestroyed()).subscribe((a) => {
            const label = this.types[a.type]?.label ?? a.type;
            this.toast.show(`New alert ${label}`, a.message, 'warn');
            this.load();
        });
    }

    change(part: Partial<{ page: number; status: string; type: string }>): void {
        this.query.update((q) => ({ ...q, page: 1, ...part }));
        this.load();
    }

    acknowledge(alert: Alert): void {
        if (this.saving()) return;
        this.saving.set(true);
        this.service.acknowledge(alert.id).pipe(
            finalize(() => this.saving.set(false))
        ).subscribe({
            next: () => {
                this.toast.show('Alert acknowledged', `Handled by ${this.auth.session()?.fullName ?? ''}`);
                this.load();
            },
            error: (e: HttpErrorResponse) => this.toast.show('Not done', apiErrors(e)[0], 'err'),
        });
    }

    resolved(): void {
        this.resolving.set(null);
        this.load();
    }

    private load(): void {
        this.service.list(this.query()).subscribe((r: PagedResult<Alert>) => {
            this.result.set(r);
            r.items.forEach((a: Alert) =>
                this.tripInfo.get(a.tripReference).subscribe((t: TripListItem | undefined) =>
                    this.trips.update((all) => ({ ...all, [a.tripReference]: t })),
                ),
            );
        });

        forkJoin(
            this.tabs.map((t) =>
                this.service.list({ status: t.value, pageSize: 1 }).pipe(map((r: PagedResult<Alert>) => r.totalCount)),
            ),
        ).subscribe((totals: number[]) => {
            this.counts.set(Object.fromEntries(this.tabs.map((t, i) => [t.label, totals[i]])));
        });
    }
}