import { Routes } from '@angular/router';
import { authGuard, roleGuard, signedInGuard } from './Core/Guards/auth-guard';

const staff = roleGuard('Admin', 'Dispatcher');
const admin = roleGuard('Admin');

export const routes: Routes = [
  { path: '', pathMatch: 'full', loadComponent: () => import('./Pages/home/home').then((m) => m.Home) },
  { path: 'login', loadComponent: () => import('./Pages/auth/login/login').then((m) => m.Login) },
  { path: 'register', loadComponent: () => import('./Pages/auth/register/register').then((m) => m.Register) },
  {
    path: 'forgot-password',
    loadComponent: () => import('./Pages/auth/forgot-password/forgot-password').then((m) => m.ForgotPassword),
  },
  {
    path: 'reset-password',
    loadComponent: () => import('./Pages/auth/reset-password/reset-password').then((m) => m.ResetPassword),
  },
  {
    path: 'change-password',
    canActivate: [signedInGuard],
    loadComponent: () => import('./Pages/auth/change-password/change-password').then((m) => m.ChangePassword),
  },
  { path: 'track/:token', loadComponent: () => import('./Pages/track/track').then((m) => m.Track) },
  {
    path: 'driver',
    canActivate: [authGuard, roleGuard('Driver')],
    loadComponent: () => import('./Shared/Layouts/driver-layout/driver-layout').then((m) => m.DriverLayout),
    children: [
      { path: 'trips', loadComponent: () => import('./Pages/driver/driver-trips/driver-trips').then((m) => m.DriverTrips) },
      { path: 'trips/:id', loadComponent: () => import('./Pages/driver/driver-trip/driver-trip').then((m) => m.DriverTrip) },
      { path: 'dashboard', loadComponent: () => import('./Pages/driver/driver-dashboard/driver-dashboard').then((m) => m.DriverDashboardPage) },
      { path: 'profile', loadComponent: () => import('./Pages/profile/profile').then((m) => m.Profile) },
    ],
  },
  {
    path: '',
    canActivate: [authGuard],
    loadComponent: () => import('./Shared/Layouts/staff-layout/staff-layout').then((m) => m.StaffLayout),
    children: [
      { path: 'dashboard', canActivate: [staff], loadComponent: () => import('./Pages/dashboard/dashboard').then((m) => m.Dashboard) },
      { path: 'live-map', canActivate: [staff], loadComponent: () => import('./Pages/live-map/live-map').then((m) => m.LiveMap) },
      { path: 'trips', canActivate: [staff], loadComponent: () => import('./Pages/trips/trip-list/trip-list').then((m) => m.TripList) },
      { path: 'trips/new', canActivate: [staff], loadComponent: () => import('./Pages/trips/trip-create/trip-create').then((m) => m.TripCreate) },
      { path: 'trips/:id', canActivate: [staff], loadComponent: () => import('./Pages/trips/trip-details/trip-details').then((m) => m.TripDetailsPage) },
      { path: 'alerts', canActivate: [staff], loadComponent: () => import('./Pages/alerts/alerts').then((m) => m.Alerts) },
      { path: 'trucks', canActivate: [staff], loadComponent: () => import('./Pages/trucks/trucks').then((m) => m.Trucks) },
      { path: 'zones', canActivate: [staff], loadComponent: () => import('./Pages/zones/zones').then((m) => m.Zones) },
      { path: 'customers', canActivate: [staff], loadComponent: () => import('./Pages/customers/customers').then((m) => m.Customers) },
      { path: 'reports', canActivate: [staff], loadComponent: () => import('./Pages/reports/reports').then((m) => m.Reports) },
      { path: 'users', canActivate: [admin], loadComponent: () => import('./Pages/users/users').then((m) => m.Users) },
      { path: 'audit-log', canActivate: [admin], loadComponent: () => import('./Pages/audit-log/audit-log').then((m) => m.AuditLog) },
      { path: 'profile', canActivate: [staff], loadComponent: () => import('./Pages/profile/profile').then((m) => m.Profile) },
    ],
  },
  { path: 'forbidden', loadComponent: () => import('./Pages/forbidden/forbidden').then((m) => m.Forbidden) },
  { path: '**', loadComponent: () => import('./Pages/not-found/not-found').then((m) => m.NotFound) },
];
