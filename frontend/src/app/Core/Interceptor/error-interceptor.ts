import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { apiErrors } from '../api';
import { AuthService } from '../Services/auth-service';
import { ToastService } from '../Services/toast-service';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  const toast = inject(ToastService);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      const isLogin = req.url.endsWith('/auth/login');
      if (error.status === 0) toast.show('No connection', 'The API is not running.', 'err');
      else if (error.status === 401 && !isLogin) auth.logout();
      else if (error.status === 403) toast.show('Not allowed', apiErrors(error)[0], 'err');
      else if (error.status === 429 && !isLogin) toast.show('Slow down', 'Too many requests.', 'warn');
      else if (error.status >= 500) toast.show('Server error', 'Try again in a moment.', 'err');
      return throwError(() => error);
    }),
  );
};
