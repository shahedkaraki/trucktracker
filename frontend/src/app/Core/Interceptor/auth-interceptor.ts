import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { api } from '../api';
import { AuthService } from '../Services/auth-service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  // sign-in must not carry an old session: the API would judge the request by that account
  const token = req.url === api('auth/login') ? null : auth.token();
  return next(token ? req.clone({ setHeaders: { Authorization: `Bearer ${token}` } }) : req);
};
