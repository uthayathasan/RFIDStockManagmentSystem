import { ChangeDetectionStrategy, Component } from '@angular/core';

@Component({
  selector: 'app-footer',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <footer class="footer">
      <span>© {{ year }} RSMS — RFID Stock Management System</span>
      <span class="version">v0.1.0 · Phase 1</span>
    </footer>
  `,
  styles: [`
    .footer {
      display: flex;
      align-items: center;
      justify-content: space-between;
      padding: 0.75rem 1.5rem;
      background: #ffffff;
      border-top: 1px solid #e5e7eb;
      color: #6c757d;
      font-size: 0.75rem;
    }

    .version {
      color: #00a896;
      font-weight: 600;
    }
  `],
})
export class FooterComponent {
  readonly year = new Date().getFullYear();
}
