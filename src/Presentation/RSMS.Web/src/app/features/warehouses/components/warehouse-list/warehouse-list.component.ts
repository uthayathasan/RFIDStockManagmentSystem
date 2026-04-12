import { ChangeDetectionStrategy, Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialog } from '@angular/material/dialog';

import { DataTableComponent } from '../../../../shared/components/data-table/data-table.component';
import { ColumnDef, DataTableState, RowAction } from '../../../../shared/components/data-table/data-table.types';
import { ConfirmDialogComponent, ConfirmDialogData } from '../../../products/components/confirm-dialog/confirm-dialog.component';
import { Warehouse } from '../../models/warehouse.model';
import { WarehouseStore } from '../../store/warehouse.store';

@Component({
  selector: 'app-warehouse-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, MatButtonModule, MatIconModule, DataTableComponent],
  providers: [WarehouseStore],
  templateUrl: './warehouse-list.component.html',
  styleUrl: './warehouse-list.component.scss',
})
export class WarehouseListComponent implements OnInit {
  private readonly store = inject(WarehouseStore);
  private readonly router = inject(Router);
  private readonly dialog = inject(MatDialog);

  readonly warehouses$ = this.store.warehouses$;
  readonly totalCount$ = this.store.totalCount$;
  readonly loading$ = this.store.loading$;

  readonly columns: ColumnDef<Record<string, unknown>>[] = [
    { key: 'code', label: 'Code', sortable: true, width: '100px' },
    { key: 'name', label: 'Name', sortable: true },
    { key: 'city', label: 'City', sortable: true },
    { key: 'country', label: 'Country', sortable: true },
    { key: 'capacity', label: 'Capacity', sortable: true, align: 'right', format: 'number' },
    { key: 'zoneCount', label: 'Zones', sortable: false, align: 'right', format: 'number' },
    { key: 'managerName', label: 'Manager', sortable: true },
    {
      key: 'isActive',
      label: 'Status',
      sortable: true,
      format: 'badge',
      formatter: (row: Record<string, unknown>) => (row['isActive'] ? 'Active' : 'Inactive'),
      badgeColor: (row: Record<string, unknown>) => (row['isActive'] ? 'success' : 'muted'),
    },
  ];

  readonly actions: RowAction<Record<string, unknown>>[] = [
    {
      label: 'View',
      icon: 'visibility',
      handler: (row: Record<string, unknown>) => this.router.navigate(['/warehouses', row['id']]),
    },
    {
      label: 'Edit',
      icon: 'edit',
      color: 'primary',
      handler: (row: Record<string, unknown>) => this.router.navigate(['/warehouses', row['id'], 'edit']),
    },
    {
      label: 'Delete',
      icon: 'delete',
      color: 'warn',
      handler: (row: Record<string, unknown>) => this.onDelete(row as unknown as Warehouse),
    },
  ];

  ngOnInit(): void {
    this.store.loadWarehouses();
  }

  onStateChange(state: DataTableState): void {
    this.store.setPage({ pageIndex: state.pageIndex + 1, pageSize: state.pageSize });
    this.store.setSort({ sortColumn: state.sortColumn, sortDirection: state.sortDirection });
    if (state.searchTerm !== undefined) {
      this.store.setSearch(state.searchTerm);
    }
    this.store.loadWarehouses();
  }

  onAddWarehouse(): void {
    this.router.navigate(['/warehouses', 'new']);
  }

  private onDelete(row: Warehouse): void {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: 'Delete Warehouse',
        message: `Are you sure you want to delete "${row.name}" (${row.code})?`,
        confirmText: 'Delete',
        confirmColor: 'warn',
      } as ConfirmDialogData,
    });

    dialogRef.afterClosed().subscribe((confirmed) => {
      if (confirmed) {
        this.store.deleteWarehouse(row.id);
      }
    });
  }
}
