import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { MatIconModule } from '@angular/material/icon';
import { MatListModule } from '@angular/material/list';
import { MatRippleModule } from '@angular/material/core';

import { AuthService } from '../../core/auth/services/auth.service';
import { NAV_SECTIONS, NavSection } from '../nav-items';

@Component({
  selector: 'app-sidebar',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    RouterLink,
    RouterLinkActive,
    MatIconModule,
    MatListModule,
    MatRippleModule,
  ],
  templateUrl: './sidebar.component.html',
  styleUrl: './sidebar.component.scss',
})
export class SidebarComponent {
  private readonly auth = inject(AuthService);

  readonly sections = computed<NavSection[]>(() => {
    const roles = this.auth.roles();
    return NAV_SECTIONS
      .map((section) => ({
        ...section,
        items: section.items.filter((item) =>
          !item.roles || item.roles.length === 0 || item.roles.some((r) => roles.includes(r))),
      }))
      .filter((section) => section.items.length > 0);
  });

  trackBySection = (_: number, section: NavSection) => section.title ?? section.items[0]?.route;
  trackByItem = (_: number, item: { route: string }) => item.route;
}
