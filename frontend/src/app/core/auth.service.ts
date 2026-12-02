import { HttpClient, HttpInterceptorFn } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { TokenResponse } from './models';

/**
 * Holds the JWT in memory only (not localStorage), so a script injected into the page can't read
 * a long-lived token from storage. Trade-off: signing in again after a full page reload.
 */
@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly token = signal<TokenResponse | null>(null);

  readonly isLoggedIn = computed(() => {
    const t = this.token();
    return !!t && new Date(t.expiresAtUtc).getTime() > Date.now();
  });

  accessToken(): string | null {
    return this.isLoggedIn() ? this.token()!.accessToken : null;
  }

  login(username: string, password: string): Observable<TokenResponse> {
    return this.http
      .post<TokenResponse>('/api/auth/token', { username, password })
      .pipe(tap((t) => this.token.set(t)));
  }

  logout(): void {
    this.token.set(null);
  }
}

/** Attaches the bearer token to same-origin API calls only, never to third-party URLs. */
export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const token = inject(AuthService).accessToken();
  if (token && req.url.startsWith('/api/')) {
    req = req.clone({ setHeaders: { Authorization: `Bearer ${token}` } });
  }
  return next(req);
};
