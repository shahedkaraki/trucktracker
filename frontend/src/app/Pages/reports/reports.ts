import { Component, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { EMPTY, Subject, catchError, switchMap } from 'rxjs';
import { ReportRow, ReportService } from '../../Core/Services/report-service';
import { ToastService } from '../../Core/Services/toast-service';
import { Icon } from '../../Shared/Components/icon/icon';
import { StatusBadge } from '../../Shared/Components/status-badge/status-badge';
import { fmtD, fmtDT } from '../../Shared/rs-view';

// yyyy-MM-dd in local time, which is what a date input uses
const day = (d: Date) => d.toLocaleDateString('en-CA');
const ago = (days: number) => day(new Date(Date.now() - days * 86_400_000));
// the chosen days run from local midnight to local midnight, sent to the API in UTC
const startOf = (date: string) => new Date(`${date}T00:00:00`).toISOString();
const endOf = (date: string) => new Date(`${date}T23:59:59`).toISOString();

@Component({
    selector: 'app-reports',
    imports: [Icon, StatusBadge],
    templateUrl: './reports.html',
    styleUrl: './reports.css',
})
export class Reports {
    private service = inject(ReportService);
    private toast = inject(ToastService);
    private ranges = new Subject<{ from: string; to: string }>();

    readonly from = signal(ago(30));
    readonly to = signal(day(new Date()));
    readonly preset = signal('30');
    readonly result = signal<{ rows: ReportRow[]; total: number } | null>(null);
    readonly busy = signal<'excel' | 'pdf' | null>(null);

    readonly fmtD = fmtD;
    readonly fmtDT = fmtDT;

    readonly totals = computed(() => {
        const r = this.result();
        if (!r) return null;
        const done = r.rows.filter((t) => t.deliveredAt);
        const onTime = done.filter((t) => Date.parse(t.deliveredAt!) <= Date.parse(t.expectedArrival)).length;
        return {
            trips: r.total,
            km: Math.round(r.rows.reduce((sum, t) => sum + (t.startedAt ? t.distanceKm : 0), 0)),
            onTime: done.length ? Math.round((100 * onTime) / done.length) : 0,
            alerts: r.rows.reduce((sum, t) => sum + t.alertCount, 0),
        };
    });

    constructor() {
        // switchMap drops the older request when the dates change again
        this.ranges
            .pipe(
                switchMap((r) =>
                    this.service.preview(startOf(r.from), endOf(r.to)).pipe(catchError(() => EMPTY)),
                ),
                takeUntilDestroyed(),
            )
            .subscribe((r) => this.result.set(r));
        this.load();
    }

    usePreset(preset: '7' | '30' | 'm'): void {
        const now = new Date();
        this.preset.set(preset);
        this.to.set(day(now));
        this.from.set(preset === 'm' ? day(new Date(now.getFullYear(), now.getMonth(), 1)) : ago(+preset));
        this.load();
    }

    load(): void {
        if (!this.validRange()) return;
        this.result.set(null);
        this.ranges.next({ from: this.from(), to: this.to() });
    }

    late(t: ReportRow): boolean {
        return !!t.deliveredAt && Date.parse(t.deliveredAt) > Date.parse(t.expectedArrival);
    }

    export(format: 'excel' | 'pdf'): void {
        if (!this.validRange()) return;
        const name = `Roadsight_Trips_${this.from()}_${this.to()}.${format === 'excel' ? 'xlsx' : 'pdf'}`;
        this.busy.set(format);
        this.service.download(startOf(this.from()), endOf(this.to()), format).subscribe({
            next: (blob) => {
                const link = document.createElement('a');
                link.href = URL.createObjectURL(blob);
                link.download = name;
                link.click();
                URL.revokeObjectURL(link.href);
                this.busy.set(null);
                this.toast.show(`${format === 'pdf' ? 'PDF' : 'Excel'} report ready`, name);
            },
            error: () => {
                this.busy.set(null);
                this.toast.show('Export failed', 'Try again in a moment.', 'err');
            },
        });
    }

    private validRange(): boolean {
        const from = this.from();
        const to = this.to();
        const problem = !from || !to
            ? 'from and to are required.'
            : to < from
                ? "'to' must be after 'from'."
                : (Date.parse(to) - Date.parse(from)) / 86_400_000 >= 366
                    ? 'The range can be at most one year.'
                    : '';
        if (problem) this.toast.show('Check the dates', problem, 'err');
        return !problem;
    }
}