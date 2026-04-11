import { Injectable, computed, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { Router } from '@angular/router';

import { environment } from '../../../../environments/environment';
import {
  AuthResponse,
  AuthUser,
  ChangePasswordRequest,
  LoginRequest,
  RefreshTokenRequest,
  RegisterRequest,
  RevokeTokenRequest,
} from '../models/auth.models';
import { TokenService } from './token.service';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly tokenService = inject(TokenService);
  private readonly router = inject(Router);
  private readonly baseUrl = `${environment.apiUrl}/auth`;

  private readonly _currentUser = signal<AuthUser | null>(this.tokenService.getUser());
  readonly currentUser = this._currentUser.asReadonly();
  readonly isAuthenticated = computed(() => this._currentUser() !== null);
  readonly roles = computed(() => this._currentUser()?.roles ?? []);

  login(request: LoginRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.baseUrl}/login`, request).pipe(
      tap((response) => this.applySession(response)),
    );
  }

  register(request: RegisterRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.baseUrl}/register`, request).pipe(
      tap((response) => this.applySession(response)),
    );
  }

  refresh(): Observable<AuthResponse> {
    const accessToken = this.tokenService.getAccessToken();
    const refreshToken = this.tokenService.getRefreshToken();
    if (!accessToken || !refreshToken) {
      throw new Error('No refresh token available');
    }
    const body: RefreshTokenRequest = { accessToken, refreshToken };
    return this.http.post<AuthResponse>(`${this.baseUrl}/refresh-token`, body).pipe(
      tap((response) => this.applySession(response)),
    );
  }

  me(): Observable<AuthUser> {
    return this.http.get<AuthUser>(`${this.baseUrl}/me`).pipe(
      tap((user) => this._currentUser.set(user)),
    );
  }

  changePassword(request: ChangePasswordRequest): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/change-password`, request);
  }

  logout(redirect = true): void {
    const refreshToken = this.tokenService.getRefreshToken();
    const finalize = () => {
      this.tokenService.clear();
      this._currentUser.set(null);
      if (redirect) {
        this.router.navigate(['/login']);
      }
    };
    if (refreshToken) {
      const body: RevokeTokenRequest = { refreshToken };
      this.http.post<void>(`${this.baseUrl}/revoke-token`, body).subscribe({
        next: finalize,
        error: finalize,
      });
    } else {
      finalize();
    }
  }

  hasAnyRole(roles: string[]): boolean {
    if (!roles?.length) return true;
    const owned = this._currentUser()?.roles ?? [];
    return roles.some((r) => owned.includes(r));
  }

  private applySession(response: AuthResponse): void {
    this.tokenService.storeSession(response);
    this._currentUser.set(response.user);
  }
}
