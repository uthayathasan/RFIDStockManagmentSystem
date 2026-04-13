import { ChangeDetectionStrategy, Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialog } from '@angular/material/dialog';

import { DataTableComponent } from '../../../../shared/components/data-table/data-table.component';
import { ColumnDef, DataTableState, RowAction } from '../../../../shared/components/data-table/data-table.types';
import { NotificationService } from '../../../../core/services/notification.service';
import { RfidTag, TAG_STATUS_LABELS, TAG_TYPE_LABELS, TagStatus } from '../../models/rfid.model';
import { RfidTagStore } from '../../store/rfid-tag.store';
import { RfidService } from '../../services/rfid.service';
import { TagAssignDialogComponent, TagAssignDialogData } from '../tag-assign-dialog/tag-assign-dialog.component';
import {
  ConfirmDialogComponent,
  ConfirmDialogData,
} from '../../../products/components/confirm-dialog/confirm-dialog.component';

@Component({
  selector: 'app-tag-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, MatButtonModule, MatIconModule, DataTableComponent],
  providers: [RfidTagStore],
  templateUrl: './tag-list.component.html',
  styleUrl: './tag-list.component.scss',
})
export class TagListComponent implements OnInit {
  private readonly store = inject(RfidTagStore);
  private readonly rfidService = inject(RfidService);
  private readonly router = inject(Router);
  private readonly dialog = inject(MatDialog);
  private readonly notification = inject(NotificationService);

  readonly tags$ = this.store.tags$;
  readonly totalCount$ = this.store.totalCount$;
  readonly loading$ = this.store.loading$;

  readonly columns: ColumnDef<Record<string, unknown>>[] = [
    { key: 'epc', label: 'EPC', sortable: true },
    {
      key: 'tagType',
      label: 'Type',
      sortable: true,
      formatter: (row: Record<string, unknown>) => TAG_TYPE_LABELS[row['tagType'] as number] ?? '—',
    },
    {
      key: 'status',
      label: 'Status',
      sortable: true,
      format: 'badge',
      formatter: (row: Record<string, unknown>) => TAG_STATUS_LABELS[row['status'] as number] ?? '—',
      badgeColor: (row: Record<string, unknown>) => {
        switch (row['status'] as TagStatus) {
          case TagStatus.Active: return 'success';
          case TagStatus.Unassigned: return 'info';
          case TagStatus.Deactivated: return 'muted';
          case TagStatus.Damaged: case TagStatus.Lost: return 'warn';
          default: return 'muted';
        }
      },
    },
    { key: 'productSku', label: 'Product SKU', sortable: false },
    { key: 'productName', label: 'Product', sortable: false },
    { key: 'serialNumber', label: 'Serial #', sortable: true },
    { key: 'batchNumber', label: 'Batch', sortable: false },
  ];

  readonly actions: RowAction<Record<string, unknown>>[] = [
    {
      label: 'Assign',
      icon: 'link',
      color: 'primary',
      handler: (row: Record<string, unknown>) => this.onAssign(row as unknown as RfidTag),
    },
    {
      label: 'Deactivate',
      icon: 'block',
      color: 'warn',
      handler: (row: Record<string, unknown>) => this.onDeactivate(row as unknown as RfidTag),
    },
  ];

  ngOnInit(): void {
    this.store.loadTags();
  }

  onStateChange(state: DataTableState): void {
    this.store.setPage({ pageIndex: state.pageIndex + 1, pageSize: state.pageSize });
    this.store.setSort({ sortColumn: state.sortColumn, sortDirection: state.sortDirection });
    if (state.searchTerm !== undefined) {
      this.store.setSearch(state.searchTerm);
    }
    this.store.loadTags();
  }

  onRegisterTag(): void {
    this.router.navigate(['/rfid-management', 'tags', 'register']);
  }

  private onAssign(tag: RfidTag): void {
    if (tag.status !== TagStatus.Unassigned) {
      this.notification.warning('Only unassigned tags can be assigned');
      return;
    }

    const dialogRef = this.dialog.open(TagAssignDialogComponent, {
      width: '480px',
      data: { epc: tag.epc } as TagAssignDialogData,
    });

    dialogRef.afterClosed().subscribe((result) => {
      if (result) {
        this.rfidService.assignTag(result).subscribe({
          next: () => {
            this.notification.success('Tag assigned successfully');
            this.store.loadTags();
          },
          error: () => this.notification.error('Failed to assign tag'),
        });
      }
    });
  }

  private onDeactivate(tag: RfidTag): void {
    if (tag.status === TagStatus.Deactivated) {
      this.notification.warning('Tag is already deactivated');
      return;
    }

    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: 'Deactivate Tag',
        message: `Are you sure you want to deactivate tag "${tag.epc}"?`,
        confirmText: 'Deactivate',
        confirmColor: 'warn',
      } as ConfirmDialogData,
    });

    dialogRef.afterClosed().subscribe((confirmed) => {
      if (confirmed) {
        this.rfidService.deactivateTag({ epc: tag.epc }).subscribe({
          next: () => {
            this.notification.success('Tag deactivated');
            this.store.loadTags();
          },
          error: () => this.notification.error('Failed to deactivate tag'),
        });
      }
    });
  }
}
