import { Injectable, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, tap, throwError } from 'rxjs';
import { ApiClient } from './api-client';
import { LoginRequest } from '../models/api-models';

const TOKEN_KEY = 'garagelog.accessToken';
const EXPIRY_KEY = 'garagelog.expiresAt';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly api = inject(ApiClient);
  private readonly router = inject(Router);
  private readonly token = signal<string | null>(sessionStorage.getItem(TOKEN_KEY));

  readonly isAuthenticated = signal(this.hasValidSession());

  login(request: LoginRequest) {
    return this.api.login(request).pipe(
      tap((response) => {
        sessionStorage.setItem(TOKEN_KEY, response.accessToken);
        sessionStorage.setItem(EXPIRY_KEY, response.expiresAt);
        this.token.set(response.accessToken);
        this.isAuthenticated.set(true);
      }),
      catchError((error) => {
        this.clearSession();
        return throwError(() => error);
      })
    );
  }

  logout(): void {
    this.clearSession();
    void this.router.navigate(['/login']);
  }

  getToken(): string | null {
    return this.token();
  }

  handleUnauthorized(): void {
    this.clearSession();
    void this.router.navigate(['/login'], {
      queryParams: { expired: 'true' }
    });
  }

  private hasValidSession(): boolean {
    const token = sessionStorage.getItem(TOKEN_KEY);
    const expiresAt = sessionStorage.getItem(EXPIRY_KEY);
    return Boolean(token && expiresAt && new Date(expiresAt).getTime() > Date.now());
  }

  private clearSession(): void {
    sessionStorage.removeItem(TOKEN_KEY);
    sessionStorage.removeItem(EXPIRY_KEY);
    this.token.set(null);
    this.isAuthenticated.set(false);
  }
}
