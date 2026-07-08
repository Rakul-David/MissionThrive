import { HttpClient } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';

import { environment } from '../../../environments/environment';
import { LoginRequest, LoginResponse } from '../models/admin.models';

const TOKEN_KEY = 'arise_admin_token';
const EXP_KEY = 'arise_admin_exp';
const USER_KEY = 'arise_admin_user';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly baseUrl = `${environment.apiBaseUrl}/auth`;

  /** Reactive username for the header; null when signed out. */
  readonly currentUser = signal<string | null>(this.readUser());

  login(request: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.baseUrl}/login`, request).pipe(
      tap((response) => this.storeSession(response))
    );
  }

  get token(): string | null {
    return this.safeGet(TOKEN_KEY);
  }

  isAuthenticated(): boolean {
    const token = this.token;
    const expiry = this.safeGet(EXP_KEY);
    if (!token || !expiry) {
      return false;
    }
    return new Date(expiry).getTime() > Date.now();
  }

  /** Clears the session without navigating (used by the interceptor on 401). */
  clearSession(): void {
    [TOKEN_KEY, EXP_KEY, USER_KEY].forEach((key) => this.safeRemove(key));
    this.currentUser.set(null);
  }

  logout(): void {
    this.clearSession();
    this.router.navigate(['/admin/login']);
  }

  private storeSession(response: LoginResponse): void {
    this.safeSet(TOKEN_KEY, response.token);
    this.safeSet(EXP_KEY, response.expiresAtUtc);
    this.safeSet(USER_KEY, response.username);
    this.currentUser.set(response.username);
  }

  private readUser(): string | null {
    return this.safeGet(USER_KEY);
  }

  // localStorage guarded in case of non-browser contexts.
  private safeGet(key: string): string | null {
    try {
      return localStorage.getItem(key);
    } catch {
      return null;
    }
  }

  private safeSet(key: string, value: string): void {
    try {
      localStorage.setItem(key, value);
    } catch {
      /* ignore */
    }
  }

  private safeRemove(key: string): void {
    try {
      localStorage.removeItem(key);
    } catch {
      /* ignore */
    }
  }
}
