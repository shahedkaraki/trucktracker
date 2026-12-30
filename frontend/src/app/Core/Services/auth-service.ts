import { HttpClient } from '@angular/common/http';
import { Service, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import {
  LoginRequest,
  LoginResponse,
  RegisterRequest,
  ForgotPasswordRequest,
  ResetPasswordRequest
} from '../../Models/auth-dto';
import { api } from '../api';

const KEY = 'roadsight-session';

@Service()
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);

  readonly session = signal<LoginResponse | null>(JSON.parse(localStorage.getItem(KEY) ?? 'null'));

  login(request: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(api('auth/login'), request).pipe(tap((s) => this.save(s)));
  }

  register(request: RegisterRequest): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(api('auth/register'), request);
  }

  forgotPassword(request: ForgotPasswordRequest): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(api('auth/forgot-password'), request);
  }

  resetPassword(request: ResetPasswordRequest): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(api('auth/reset-password'), request);
  }

  token(): string | null {
    return this.session()?.token ?? null;
  }

  isLoggedIn(): boolean {
    const s = this.session();
    return !!s && new Date(s.expiresAt) > new Date();
  }

  homeUrl(): string {
    return this.session()?.role === 'Driver' ? '/driver/trips' : '/dashboard';
  }

  passwordChanged(): void {
    const s = this.session();
    if (s) this.save({ ...s, mustChangePassword: false });
  }

  logout(): void {
    localStorage.removeItem(KEY);
    this.session.set(null);
    this.router.navigateByUrl('/login');
  }

  private save(session: LoginResponse): void {
    localStorage.setItem(KEY, JSON.stringify(session));
    this.session.set(session);
  }
}
