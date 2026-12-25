import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { Role } from '../../Models/common-dto';
import { AuthService } from '../Services/auth-service';

export const authGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);
  if (!auth.isLoggedIn()) return router.parseUrl('/login');
  if (auth.session()!.mustChangePassword) return router.parseUrl('/change-password');
  return true;
};

export const signedInGuard: CanActivateFn = () =>
  inject(AuthService).isLoggedIn() || inject(Router).parseUrl('/login');

export const roleGuard = (...roles: Role[]): CanActivateFn => () => {
  const role = inject(AuthService).session()?.role;
  return (!!role && roles.includes(role)) || inject(Router).parseUrl('/forbidden');
};
