import { HttpErrorResponse, HttpParams } from '@angular/common/http';
import { environment } from '../../environments/environment';

export const api = (path: string): string => `${environment.apiUrl}/api/${path}`;

// Photos come back as "/images/...": they live on the API server.
export const mediaUrl = (path: string | null): string => (path ? `${environment.apiUrl}${path}` : '');

// Turns { page: 1, search: '' } into ?page=1 (empty values are left out).
export function toParams(query: object): HttpParams {
  let params = new HttpParams();
  for (const [key, value] of Object.entries(query)) {
    if (value !== null && value !== undefined && value !== '') params = params.set(key, String(value));
  }
  return params;
}

// The API answers errors as ProblemDetails: { title, detail, errors }.
export function apiErrors(error: HttpErrorResponse): string[] {
  const body = error.error;
  if (body?.errors) return Object.values(body.errors as Record<string, string[]>).flat();
  return [body?.detail || body?.title || 'Something went wrong. Try again.'];
}
