import { DatePipe } from '@angular/common';
import { Component, ElementRef, OnDestroy, afterNextRender, inject, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { Chart, registerables } from 'chart.js';
import { catchError, forkJoin, map, of } from 'rxjs';
import { AlertService } from '../../Core/Services/alert-service';
import { AuthService } from '../../Core/Services/auth-service';
import { DashboardService } from '../../Core/Services/dashboard-service';
import { LiveService } from '../../Core/Services/live-service';
import { Alert } from '../../Models/alert-dto';
import { AlertTypeCount, DailyCount, Kpis } from '../../Models/dashboard-dto';
import { EmptyState } from '../../Shared/Components/empty-state/empty-state';
import { Icon } from '../../Shared/Components/icon/icon';
import { STATUS, StatusBadge } from '../../Shared/Components/status-badge/status-badge';
import { AgoPipe } from '../../Shared/Pipes/ago-pipe';

Chart.register(...registerables);

@Component({
  selector: 'app-dashboard',
  imports: [DatePipe, RouterLink, Icon, StatusBadge, EmptyState, AgoPipe],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css',
})
export class Dashboard implements OnDestroy {
  private service = inject(DashboardService);
  private alertService = inject(AlertService);

  private line = viewChild.required<ElementRef<HTMLCanvasElement>>('line');
  private bar = viewChild.required<ElementRef<HTMLCanvasElement>>('bar');

  private charts: Chart[] = [];
  private days: DailyCount[] = [];
  private types: AlertTypeCount[] = [];

  private theme = new MutationObserver(() => this.draw());

  readonly name = inject(AuthService).session()?.fullName.split(' ')[0];

  readonly today = new Date().toLocaleDateString('en-GB', {
    weekday: 'long',
    day: 'numeric',
    month: 'long',
  });

  readonly greeting =
    new Date().getHours() < 12
      ? 'Good morning'
      : new Date().getHours() < 18
        ? 'Good afternoon'
        : 'Good evening';

  readonly icons = STATUS;

  readonly kpis = signal<Kpis | null>(null);
  readonly alerts = signal<Alert[] | null>(null);

  readonly fleet = toSignal(
    this.service.fleetSize().pipe(catchError(() => of(undefined))),
  );

  readonly trucks = toSignal(
    forkJoin([
      this.service.onTheRoad(),
      this.service.tripsInTransit(),
    ]).pipe(
      map(([trucks, trips]) =>
        trucks.map((t) => ({
          ...t,
          customerName: trips.find((x) => x.id === t.tripId)?.customerName ?? '',
        })),
      ),
      catchError(() => of(undefined)),
    ),
  );

  constructor() {
    this.load();

    inject(LiveService).alerts
      .pipe(takeUntilDestroyed())
      .subscribe(() => this.load());

    afterNextRender(() => {
      forkJoin([
        this.service.tripsCompleted(),
        this.service.alertsByType(),
      ]).subscribe(([days, types]) => {
        this.days = days;
        this.types = types;
        this.draw();
      });

      this.theme.observe(document.documentElement, {
        attributeFilter: ['data-bs-theme'],
      });
    });
  }

  ngOnDestroy(): void {
    this.theme.disconnect();
    this.charts.forEach((c) => c.destroy());
  }

  plate(number: string | null): string {
    return (number ?? '').replace('JO-', '');
  }

  plateOf(tripId: number): string {
    return this.trucks()?.find((t) => t.tripId === tripId)?.truckPlate ?? '';
  }

  private load(): void {
    this.service.kpis().subscribe((k) => this.kpis.set(k));

    forkJoin([
      this.alertService.list({ status: 'Open', pageSize: 4 }),
      this.alertService.list({ status: 'Acknowledged', pageSize: 4 }),
    ]).subscribe(([open, seen]) =>
      this.alerts.set(
        [...open.items, ...seen.items]
          .sort((a, b) => b.createdAt.localeCompare(a.createdAt))
          .slice(0, 4),
      ),
    );
  }

  private draw(): void {
    this.charts.forEach((c) => c.destroy());

    const css = (name: string) =>
      getComputedStyle(document.documentElement).getPropertyValue(name).trim();

    const dark =
      document.documentElement.getAttribute('data-bs-theme') === 'dark';

    const primary = css('--rs-primary');
    const grid = css('--rs-border');

    Chart.defaults.font.family = css('--rs-font-body');
    Chart.defaults.color = css('--rs-muted');

    const y = {
      beginAtZero: true,
      grid: { color: grid },
      border: { display: false },
      ticks: { precision: 0 },
    };

    const context = this.line().nativeElement.getContext('2d')!;

    const fill = context.createLinearGradient(0, 0, 0, 260);
    fill.addColorStop(0, primary + '44');
    fill.addColorStop(1, primary + '00');

    const line = new Chart(context, {
      type: 'line',
      data: {
        labels: this.days.map((d) =>
          new Date(d.day).toLocaleDateString('en-GB', {
            day: 'numeric',
            month: 'short',
          }),
        ),
        datasets: [
          {
            label: 'Trips completed',
            data: this.days.map((d) => d.count),
            borderColor: primary,
            backgroundColor: fill,
            fill: true,
            tension: 0.35,
            borderWidth: 2.5,
            pointRadius: 0,
            pointHoverRadius: 5,
            pointBackgroundColor: primary,
          },
        ],
      },
      options: {
        maintainAspectRatio: false,
        interaction: { mode: 'index', intersect: false },
        plugins: { legend: { display: false } },
        scales: {
          x: {
            grid: { display: false },
            ticks: {
              maxRotation: 0,
              autoSkip: true,
              maxTicksLimit: 7,
            },
          },
          y,
        },
      },
    });

    const count = (type: string) =>
      this.types.find((t) => t.type === type)?.count ?? 0;

    const bar = new Chart(this.bar().nativeElement, {
      type: 'bar',
      data: {
        labels: ['Speeding', 'Restricted zone'],
        datasets: [
          {
            label: 'Alerts',
            data: [count('Speeding'), count('RestrictedZone')],
            backgroundColor: dark
              ? ['#F8AE84', '#F2A0C4']
              : ['#E0601C', '#C0266A'],
            borderRadius: 8,
            maxBarThickness: 64,
          },
        ],
      },
      options: {
        maintainAspectRatio: false,
        plugins: { legend: { display: false } },
        scales: {
          x: { grid: { display: false } },
          y,
        },
      },
    });

    this.charts = [line, bar];
  }
}
