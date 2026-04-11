import { Injectable } from '@angular/core';
import { AuthResponse, AuthUser } from '../models/auth.models';

const ACCESS_TOKEN_KEY = 'rsms.accessToken';
const REFRESH_TOKEN_KEY = 'rsms.refreshToken';
const ACCESS_EXPIRES_KEY = 'rsms.accessExpiresAt';
const USER_KEY = 'rsms.user';

@Injectable({ providedIn: 'root' })
export class TokenService {
  storeSession(response: AuthResponse): void {
    localStorage.setItem(ACCESS_TOKEN_KEY, response.accessToken);
    localStorage.setItem(REFRESH_TOKEN_KEY, response.refreshToken);
    localStorage.setItem(ACCESS_EXPIRES_KEY, response.accessTokenExpiresAt);
    localStorage.setItem(USER_KEY, JSON.stringify(response.user));
  }

  clear(): void {
    localStorage.removeItem(ACCESS_TOKEN_KEY);
    localStorage.removeItem(REFRESH_TOKEN_KEY);
    localStorage.removeItem(ACCESS_EXPIRES_KEY);
    localStorage.removeItem(USER_KEY);
  }

  getAccessToken(): string | null {
    return localStorage.getItem(ACCESS_TOKEN_KEY);
  }

  getRefreshToken(): string | null {
    return localStorage.getItem(REFRESH_TOKEN_KEY);
  }

  getUser(): AuthUser | null {
    const raw = localStorage.getItem(USER_KEY);
    return raw ? (JSON.parse(raw) as AuthUser) : null;
  }

  isAccessTokenExpired(): boolean {
    const expiresAt = localStorage.getItem(ACCESS_EXPIRES_KEY);
    if (!expiresAt) return true;
    return new Date(expiresAt).getTime() <= Date.now();
  }

  hasValidSession(): boolean {
    return !!this.getAccessToken() && !!this.getRefreshToken();
  }
}
