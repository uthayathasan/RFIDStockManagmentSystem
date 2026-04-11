import { ChangeDetectionStrategy, Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-placeholder-page',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, MatCardModule, MatIconModule],
  template: `
    <mat-card class="placeholder">
      <mat-card-content>
        <mat-icon class="placeholder-icon">{{ icon }}</mat-icon>
        <h2>{{ title }}</h2>
        <p>{{ description }}</p>
        <span class="phase">{{ phase }}</span>
      </mat-card-content>
    </mat-card>
  `,
  styles: [`
    .placeholder {
      max-width: 640px;
      margin: 4rem auto;
      text-align: center;
      padding: 3rem 2rem;
    }
    .placeholder-icon {
      font-size: 64px;
      width: 64px;
      height: 64px;
      color: #00a896;
    }
    h2 {
      margin: 1rem 0 0.5rem;
      color: #1e3a5f;
    }
    p {
      color: #6c757d;
      margin: 0 0 1rem;
    }
    .phase {
      display: inline-block;
      padding: 0.25rem 0.75rem;
      border-radius: 999px;
      background: #f1f3f5;
      color: #457b9d;
      font-size: 0.75rem;
      font-weight: 600;
      text-transform: uppercase;
      letter-spacing: 0.5px;
    }
  `],
})
export class PlaceholderPageComponent {
  @Input() title = 'Coming Soon';
  @Input() description = 'This module will be available in an upcoming phase.';
  @Input() icon = 'construction';
  @Input() phase = 'Planned';
}
