import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';

import { AuthService } from '../services/auth.service';
import { NotificationService } from '../../services/notification.service';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const router = inject(Router);
  const auth = inject(AuthService);
  const notify = inject(NotificationService);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      const message = extractMessage(error);

      switch (error.status) {
        case 0:
          notify.error('Cannot reach the server. Check your connection.');
          break;
        case 401:
          auth.logout();
          router.navigate(['/login']);
          notify.warning('Session expired. Please sign in again.');
          break;
        case 403:
          notify.error('You do not have permission to perform that action.');
          break;
        case 404:
          notify.warning(message ?? 'Resource not found.');
          break;
        case 409:
          notify.warning(message ?? 'Conflict — the resource already exists.');
          break;
        case 422:
        case 400:
          notify.warning(message ?? 'Validation failed.');
          break;
        default:
          if (error.status >= 500) {
            notify.error('Server error. Please try again.');
          } else if (message) {
            notify.error(message);
          }
          break;
      }

      return throwError(() => error);
    }),
  );
};

function extractMessage(error: HttpErrorResponse): string | null {
  const body = error.error;
  if (!body) return null;
  if (typeof body === 'string') return body;
  if (body.detail) return body.detail;
  if (body.title) return body.title;
  if (body.message) return body.message;
  if (Array.isArray(body.errors)) return body.errors.join('; ');
  return null;
}
