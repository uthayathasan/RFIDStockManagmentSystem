import { ChangeDetectionStrategy, Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialog } from '@angular/material/dialog';

import { DataTableComponent } from '../../../../shared/components/data-table/data-table.component';
import { ColumnDef, DataTableState, RowAction } from '../../../../shared/components/data-table/data-table.types';
import {
  ConfirmDialogComponent,
  ConfirmDialogData,
} from '../../../products/components/confirm-dialog/confirm-dialog.component';
import { RfidReader, READER_TYPE_LABELS, READER_STATUS_LABELS, ReaderStatus } from '../../models/rfid.model';
import { RfidReaderStore } from '../../store/rfid-reader.store';

@Component({
  selector: 'app-reader-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, MatButtonModule, MatIconModule, DataTableComponent],
  providers: [RfidReaderStore],
  templateUrl: './reader-list.component.html',
  styleUrl: './reader-list.component.scss',
})
export class ReaderListComponent implements OnInit {
  private readonly store = inject(RfidReaderStore);
  private readonly router = inject(Router);
  private readonly dialog = inject(MatDialog);

  readonly readers$ = this.store.readers$;
  readonly totalCount$ = this.store.totalCount$;
  readonly loading$ = this.store.loading$;

  readonly columns: ColumnDef<Record<string, unknown>>[] = [
    { key: 'serialNumber', label: 'Serial Number', sortable: true },
    {
      key: 'readerType',
      label: 'Type',
      sortable: true,
      formatter: (row: Record<string, unknown>) => READER_TYPE_LABELS[row['readerType'] as number] ?? '—',
    },
    { key: 'manufacturer', label: 'Manufacturer', sortable: true },
    { key: 'model', label: 'Model', sortable: false },
    { key: 'ipAddress', label: 'IP Address', sortable: false },
    { key: 'warehouseName', label: 'Warehouse', sortable: false },
    { key: 'zoneCode', label: 'Zone', sortable: false },
    { key: 'antennaCount', label: 'Antennas', sortable: false, align: 'right' as const },
    {
      key: 'status',
      label: 'Status',
      sortable: true,
      format: 'badge',
      formatter: (row: Record<string, unknown>) => READER_STATUS_LABELS[row['status'] as number] ?? '—',
      badgeColor: (row: Record<string, unknown>) => {
        switch (row['status'] as ReaderStatus) {
          case ReaderStatus.Online: return 'success';
          case ReaderStatus.Offline: return 'muted';
          case ReaderStatus.Maintenance: return 'info';
          case ReaderStatus.Error: return 'warn';
          default: return 'muted';
        }
      },
    },
  ];

  readonly actions: RowAction<Record<string, unknown>>[] = [
    {
      label: 'View',
      icon: 'visibility',
      handler: (row: Record<string, unknown>) => this.router.navigate(['/rfid-management', 'readers', row['id']]),
    },
    {
      label: 'Edit',
      icon: 'edit',
      color: 'primary',
      handler: (row: Record<string, unknown>) =>
        this.router.navigate(['/rfid-management', 'readers', row['id'], 'edit']),
    },
    {
      label: 'Delete',
      icon: 'delete',
      color: 'warn',
      handler: (row: Record<string, unknown>) => this.onDelete(row as unknown as RfidReader),
    },
  ];

  ngOnInit(): void {
    this.store.loadReaders();
  }

  onStateChange(state: DataTableState): void {
    this.store.setPage({ pageIndex: state.pageIndex + 1, pageSize: state.pageSize });
    this.store.setSort({ sortColumn: state.sortColumn, sortDirection: state.sortDirection });
    if (state.searchTerm !== undefined) {
      this.store.setSearch(state.searchTerm);
    }
    this.store.loadReaders();
  }

  onAddReader(): void {
    this.router.navigate(['/rfid-management', 'readers', 'new']);
  }

  private onDelete(reader: RfidReader): void {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: 'Delete Reader',
        message: `Are you sure you want to delete reader "${reader.serialNumber}"?`,
        confirmText: 'Delete',
        confirmColor: 'warn',
      } as ConfirmDialogData,
    });

    dialogRef.afterClosed().subscribe((confirmed) => {
      if (confirmed) {
        this.store.deleteReader(reader.id);
      }
    });
  }
}
