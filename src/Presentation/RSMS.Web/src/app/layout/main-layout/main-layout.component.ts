import { ChangeDetectionStrategy, Component, OnInit, ViewChild, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterOutlet } from '@angular/router';
import { MatSidenavModule, MatSidenav } from '@angular/material/sidenav';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { BreakpointObserver, Breakpoints } from '@angular/cdk/layout';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

import { HeaderComponent } from '../header/header.component';
import { SidebarComponent } from '../sidebar/sidebar.component';
import { FooterComponent } from '../footer/footer.component';
import { LoadingService } from '../../core/services/loading.service';
import { AuthService } from '../../core/auth/services/auth.service';

@Component({
  selector: 'app-main-layout',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    RouterOutlet,
    MatSidenavModule,
    MatProgressBarModule,
    HeaderComponent,
    SidebarComponent,
    FooterComponent,
  ],
  templateUrl: './main-layout.component.html',
  styleUrl: './main-layout.component.scss',
})
export class MainLayoutComponent implements OnInit {
  private readonly breakpoints = inject(BreakpointObserver);
  private readonly loading = inject(LoadingService);
  private readonly auth = inject(AuthService);

  @ViewChild('sidenav') sidenav?: MatSidenav;

  readonly isHandset = signal(false);
  readonly isLoading = this.loading.isLoading;

  constructor() {
    this.breakpoints
      .observe([Breakpoints.HandsetPortrait, Breakpoints.HandsetLandscape, Breakpoints.TabletPortrait])
      .pipe(takeUntilDestroyed())
      .subscribe((state) => this.isHandset.set(state.matches));
  }

  ngOnInit(): void {
    if (this.auth.isAuthenticated()) {
      this.auth.me().subscribe({ error: () => undefined });
    }
  }

  toggleSidenav(): void {
    this.sidenav?.toggle();
  }
}
