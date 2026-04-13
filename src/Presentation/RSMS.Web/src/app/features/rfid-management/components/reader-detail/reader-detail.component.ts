import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatDialog } from '@angular/material/dialog';

import { NotificationService } from '../../../../core/services/notification.service';
import { RfidService } from '../../services/rfid.service';
import {
  RfidReader, PingResult, READER_TYPE_LABELS, READER_STATUS_LABELS, ReaderStatus,
} from '../../models/rfid.model';
import {
  ConfirmDialogComponent,
  ConfirmDialogData,
} from '../../../products/components/confirm-dialog/confirm-dialog.component';

@Component({
  selector: 'app-reader-detail',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, MatCardModule, MatButtonModule, MatIconModule, MatChipsModule],
  templateUrl: './reader-detail.component.html',
  styleUrl: './reader-detail.component.scss',
})
export class ReaderDetailComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly rfidService = inject(RfidService);
  private readonly notification = inject(NotificationService);
  private readonly dialog = inject(MatDialog);

  readonly reader = signal<RfidReader | null>(null);
  readonly loading = signal(true);
  readonly pinging = signal(false);
  private readerId!: number;

  readonly readerTypeLabels = READER_TYPE_LABELS;
  readonly readerStatusLabels = READER_STATUS_LABELS;

  ngOnInit(): void {
    this.readerId = +this.route.snapshot.paramMap.get('id')!;
    this.loadReader();
  }

  get statusClass(): string {
    const r = this.reader();
    if (!r) return '';
    switch (r.status) {
      case ReaderStatus.Online: return 'chip-online';
      case ReaderStatus.Offline: return 'chip-offline';
      case ReaderStatus.Error: return 'chip-error';
      case ReaderStatus.Maintenance: return 'chip-maintenance';
      default: return '';
    }
  }

  onEdit(): void {
    this.router.navigate(['/rfid-management', 'readers', this.readerId, 'edit']);
  }

  onDelete(): void {
    const r = this.reader();
    if (!r) return;

    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: 'Delete Reader',
        message: `Are you sure you want to delete reader "${r.serialNumber}"?`,
        confirmText: 'Delete',
        confirmColor: 'warn',
      } as ConfirmDialogData,
    });

    dialogRef.afterClosed().subscribe((confirmed) => {
      if (confirmed) {
        this.rfidService.deleteReader(this.readerId).subscribe({
          next: () => {
            this.notification.success('Reader deleted');
            this.router.navigate(['/rfid-management', 'readers']);
          },
          error: () => this.notification.error('Failed to delete reader'),
        });
      }
    });
  }

  onPing(): void {
    this.pinging.set(true);
    this.rfidService.pingReader(this.readerId).subscribe({
      next: (result: PingResult) => {
        this.pinging.set(false);
        this.notification.success(`Ping OK — heartbeat recorded at ${new Date(result.heartbeatRecordedAt).toLocaleTimeString()}`);
        this.loadReader();
      },
      error: () => {
        this.pinging.set(false);
        this.notification.error('Ping failed');
      },
    });
  }

  onBack(): void {
    this.router.navigate(['/rfid-management', 'readers']);
  }

  private loadReader(): void {
    this.rfidService.getReaderById(this.readerId).subscribe({
      next: (reader) => {
        this.reader.set(reader);
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
        this.notification.error('Reader not found');
        this.router.navigate(['/rfid-management', 'readers']);
      },
    });
  }
}
