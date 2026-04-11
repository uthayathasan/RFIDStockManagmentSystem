import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-forbidden',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterLink, MatButtonModule, MatIconModule],
  template: `
    <div class="error-page">
      <mat-icon class="error-icon">block</mat-icon>
      <h1>403 — Access Denied</h1>
      <p>You don't have permission to view this page.</p>
      <a mat-flat-button color="primary" routerLink="/dashboard">Back to Dashboard</a>
    </div>
  `,
  styles: [`
    .error-page {
      max-width: 480px;
      margin: 4rem auto;
      text-align: center;
    }
    .error-icon {
      font-size: 80px;
      width: 80px;
      height: 80px;
      color: #e63946;
    }
    h1 { color: #1e3a5f; margin: 1rem 0 0.5rem; }
    p { color: #6c757d; margin-bottom: 1.5rem; }
  `],
})
export class ForbiddenComponent {}
