import { Component, ElementRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Router } from '@angular/router';
import { LiveService } from '../../../Core/Services/live-service';
import { NotificationService } from '../../../Core/Services/notification-service';
import { ToastService } from '../../../Core/Services/toast-service';
import { AppNotification } from '../../../Models/user-dto';
import { AgoPipe } from '../../Pipes/ago-pipe';
import { EmptyState } from '../empty-state/empty-state';
import { Icon } from '../icon/icon';

const LOOK: Record<string, { icon: string; tone: string }> = {
  'Trip assigned': { icon: 'send', tone: 'dispatched' },
  'Trip cancelled': { icon: 'circle-x', tone: 'cancelled' },
  'Trip started': { icon: 'play', tone: 'intransit' },
  'Trip delivered': { icon: 'package-check', tone: 'delivered' },
  'Stop arrived': { icon: 'map-pin', tone: 'intransit' },
};

@Component({
  selector: 'rs-notification-bell, app-notification-bell',
  imports: [Icon, AgoPipe, EmptyState],
  templateUrl: './notification-bell.html',
  styleUrl: './notification-bell.css',
  host: {
    '(document:click)': 'outside($event)',
    '(document:keydown.escape)': 'open.set(false)',
  },
})
export class NotificationBell {
  private service = inject(NotificationService);
  private router = inject(Router);
  private toast = inject(ToastService);
  private element = inject<ElementRef<HTMLElement>>(ElementRef);

  readonly open = signal(false);
  readonly unread = signal(0);
  readonly items = signal<AppNotification[]>([]);

  constructor() {
    this.refresh();

    inject(LiveService)
      .notifications.pipe(takeUntilDestroyed())
      .subscribe((n) => {
        // the live map shows its own message for a new alert
        if (n.title !== 'New alert' || !this.router.url.startsWith('/live-map')) {
          this.toast.show(n.title, n.message);
        }
        this.refresh();
      });
  }

  look(n: AppNotification): { icon: string; tone: string } {
    if (n.title === 'New alert') {
      return n.message.includes('Restricted')
        ? { icon: 'shield-alert', tone: 'restrictedzone' }
        : { icon: 'gauge', tone: 'speeding' };
    }

    return LOOK[n.title] ?? { icon: 'bell', tone: '' };
  }

  toggle(): void {
    this.open.update((v) => !v);

    if (this.open()) {
      this.service.list().subscribe((r) => this.items.set(r.items));
    }
  }

  outside(event: Event): void {
    if (!this.element.nativeElement.contains(event.target as Node)) {
      this.open.set(false);
    }
  }

  select(n: AppNotification): void {
    this.open.set(false);
    this.service.read(n.id).subscribe(() => this.refresh());

    if (n.link) {
      this.router.navigateByUrl(n.link);
    }
  }

  readAll(): void {
    this.service.readAll().subscribe(() => {
      this.items.update((list) =>
        list.map((n) => ({ ...n, isRead: true })),
      );

      this.unread.set(0);
      this.toast.show('All notifications marked as read');
    });
  }

  private refresh(): void {
    this.service.unreadCount().subscribe((count) => this.unread.set(count));

    if (this.open()) {
      this.service.list().subscribe((r) => this.items.set(r.items));
    }
  }
}