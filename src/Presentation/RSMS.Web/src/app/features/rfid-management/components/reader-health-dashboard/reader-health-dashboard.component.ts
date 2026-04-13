import { ChangeDetectionStrategy, Component, OnInit, OnDestroy, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';

import { NotificationService } from '../../../../core/services/notification.service';
import { RfidService } from '../../services/rfid.service';
import { RfidReader, READER_STATUS_LABELS, READER_TYPE_LABELS, ReaderStatus } from '../../models/rfid.model';

@Component({
  selector: 'app-reader-health-dashboard',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, MatCardModule, MatButtonModule, MatIconModule, MatChipsModule],
  templateUrl: './reader-health-dashboard.component.html',
  styleUrl: './reader-health-dashboard.component.scss',
})
export class ReaderHealthDashboardComponent implements OnInit, OnDestroy {
  private readonly rfidService = inject(RfidService);
  private readonly notification = inject(NotificationService);
  private readonly router = inject(Router);

  readonly readers = signal<RfidReader[]>([]);
  readonly loading = signal(true);
  private refreshInterval: ReturnType<typeof setInterval> | null = null;

  readonly statusLabels = READER_STATUS_LABELS;
  readonly typeLabels = READER_TYPE_LABELS;

  ngOnInit(): void {
    this.loadReaders();
    // Auto-refresh every 30 seconds
    this.refreshInterval = setInterval(() => this.loadReaders(), 30000);
  }

  ngOnDestroy(): void {
    if (this.refreshInterval) {
      clearInterval(this.refreshInterval);
    }
  }

  get onlineCount(): number {
    return this.readers().filter(r => r.status === ReaderStatus.Online).length;
  }

  get offlineCount(): number {
    return this.readers().filter(r => r.status === ReaderStatus.Offline).length;
  }

  get errorCount(): number {
    return this.readers().filter(r => r.status === ReaderStatus.Error).length;
  }

  get maintenanceCount(): number {
    return this.readers().filter(r => r.status === ReaderStatus.Maintenance).length;
  }

  statusClass(status: ReaderStatus): string {
    switch (status) {
      case ReaderStatus.Online: return 'status-online';
      case ReaderStatus.Offline: return 'status-offline';
      case ReaderStatus.Error: return 'status-error';
      case ReaderStatus.Maintenance: return 'status-maintenance';
      default: return '';
    }
  }

  statusIcon(status: ReaderStatus): string {
    switch (status) {
      case ReaderStatus.Online: return 'check_circle';
      case ReaderStatus.Offline: return 'cancel';
      case ReaderStatus.Error: return 'error';
      case ReaderStatus.Maintenance: return 'build';
      default: return 'help';
    }
  }

  onRefresh(): void {
    this.loadReaders();
  }

  onPing(reader: RfidReader): void {
    this.rfidService.pingReader(reader.id).subscribe({
      next: () => {
        this.notification.success(`Ping OK: ${reader.serialNumber}`);
        this.loadReaders();
      },
      error: () => this.notification.error(`Ping failed: ${reader.serialNumber}`),
    });
  }

  onViewReader(reader: RfidReader): void {
    this.router.navigate(['/rfid-management', 'readers', reader.id]);
  }

  private loadReaders(): void {
    this.rfidService.getReaders({ pageSize: 100 }).subscribe({
      next: (result) => {
        this.readers.set(result.items);
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
        this.notification.error('Failed to load reader status');
      },
    });
  }
}
