import { ChangeDetectionStrategy, Component, EventEmitter, Output, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NavigationEnd, Router, RouterLink } from '@angular/router';
import { filter } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MatButtonModule } from '@angular/material/button';
import { MatDividerModule } from '@angular/material/divider';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatMenuModule } from '@angular/material/menu';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatBadgeModule } from '@angular/material/badge';
import { MatTooltipModule } from '@angular/material/tooltip';

import { AuthService } from '../../core/auth/services/auth.service';
import { NAV_SECTIONS } from '../nav-items';

interface Crumb {
  label: string;
  url: string;
}

@Component({
  selector: 'app-header',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    FormsModule,
    RouterLink,
    MatToolbarModule,
    MatButtonModule,
    MatIconModule,
    MatMenuModule,
    MatFormFieldModule,
    MatInputModule,
    MatDividerModule,
    MatBadgeModule,
    MatTooltipModule,
  ],
  templateUrl: './header.component.html',
  styleUrl: './header.component.scss',
})
export class HeaderComponent {
  private readonly router = inject(Router);
  private readonly auth = inject(AuthService);

  @Output() readonly toggleSidebar = new EventEmitter<void>();

  readonly user = this.auth.currentUser;
  readonly initials = computed(() => {
    const u = this.user();
    if (!u) return '?';
    return `${u.firstName?.[0] ?? ''}${u.lastName?.[0] ?? ''}`.toUpperCase() || u.email[0].toUpperCase();
  });

  readonly searchTerm = signal('');
  readonly crumbs = signal<Crumb[]>([{ label: 'Dashboard', url: '/dashboard' }]);
  readonly unreadAlerts = signal(0); // hook into alert service later

  constructor() {
    this.router.events
      .pipe(filter((e): e is NavigationEnd => e instanceof NavigationEnd), takeUntilDestroyed())
      .subscribe((event) => this.crumbs.set(this.buildCrumbs(event.urlAfterRedirects)));
  }

  onSearch(): void {
    const term = this.searchTerm().trim();
    if (!term) return;
    this.router.navigate(['/inventory'], { queryParams: { q: term } });
  }

  logout(): void {
    this.auth.logout();
  }

  private buildCrumbs(url: string): Crumb[] {
    const cleanUrl = url.split('?')[0];
    const segments = cleanUrl.split('/').filter(Boolean);
    if (segments.length === 0) {
      return [{ label: 'Dashboard', url: '/dashboard' }];
    }
    const crumbs: Crumb[] = [];
    let acc = '';
    for (const segment of segments) {
      acc += `/${segment}`;
      crumbs.push({ label: this.labelFor(segment, acc), url: acc });
    }
    return crumbs;
  }

  private labelFor(segment: string, fullPath: string): string {
    for (const section of NAV_SECTIONS) {
      const match = section.items.find((item) => item.route === fullPath);
      if (match) return match.label;
    }
    return segment
      .split('-')
      .map((s) => s.charAt(0).toUpperCase() + s.slice(1))
      .join(' ');
  }
}
