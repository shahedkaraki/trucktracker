import { Component, OnDestroy, computed, inject, signal } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../../../Core/Services/auth-service';
import { LiveService } from '../../../Core/Services/live-service';
import { Icon } from '../../Components/icon/icon';
import { NotificationBell } from '../../Components/notification-bell/notification-bell';

interface NavItem { path: string; label: string; icon: string; admin?: boolean }

@Component({
  selector: 'app-staff-layout',
  imports: [RouterOutlet, RouterLink, RouterLinkActive, Icon, NotificationBell],
  templateUrl: './staff-layout.html',
  styleUrl: './staff-layout.css',
})
export class StaffLayout implements OnDestroy {
  readonly auth = inject(AuthService);
  readonly live = inject(LiveService);
  private router = inject(Router);

  readonly menuOpen = signal(false);
  readonly userOpen = signal(false);
  readonly moreOpen = signal(false);
  readonly isAdmin = computed(() => this.auth.session()?.role === 'Admin');
  readonly initials = computed(() => (this.auth.session()?.fullName ?? '').split(' ').map((w) => w[0]).slice(0, 2).join(''));
  // the template picks the avatar colour from the person's name
  readonly avatarColor = computed(() => {
    let hue = 0;
    for (const c of this.auth.session()?.fullName ?? '') hue = (hue * 31 + c.charCodeAt(0)) % 360;
    return `hsl(${hue} 32% 38%)`;
  });

  readonly groups: { label: string; items: NavItem[] }[] = [
    { label: 'Operations', items: [
      { path: '/dashboard', label: 'Dashboard', icon: 'layout-dashboard' },
      { path: '/live-map', label: 'Live map', icon: 'map' },
      { path: '/trips', label: 'Trips', icon: 'route' },
      { path: '/alerts', label: 'Alerts', icon: 'siren' },
    ] },
    { label: 'Fleet & places', items: [
      { path: '/trucks', label: 'Trucks', icon: 'truck' },
      { path: '/zones', label: 'Zones', icon: 'map-pin' },
      { path: '/customers', label: 'Customers', icon: 'building-2' },
    ] },
    { label: 'Admin', items: [
      { path: '/users', label: 'Users', icon: 'users', admin: true },
      { path: '/reports', label: 'Reports', icon: 'file-spreadsheet' },
      { path: '/audit-log', label: 'Audit log', icon: 'history', admin: true },
    ] },
  ];

  constructor() {
    document.body.dataset['shell'] = 'staff';
    this.live.start();
    this.router.events.subscribe(() => { this.menuOpen.set(false); this.moreOpen.set(false); this.userOpen.set(false); });
  }

  ngOnDestroy(): void {
    delete document.body.dataset['shell'];
  }

  toggleTheme(): void {
    const next = document.documentElement.getAttribute('data-bs-theme') === 'dark' ? 'light' : 'dark';
    document.documentElement.setAttribute('data-bs-theme', next);
    localStorage.setItem('roadsight-theme', next);
  }

  signOut(): void {
    this.live.stop();
    this.auth.logout();
  }
}
