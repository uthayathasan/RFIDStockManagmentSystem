import { ChangeDetectionStrategy, Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialog } from '@angular/material/dialog';

import { DataTableComponent } from '../../../../shared/components/data-table/data-table.component';
import { ColumnDef, DataTableState, RowAction } from '../../../../shared/components/data-table/data-table.types';
import { ConfirmDialogComponent, ConfirmDialogData } from '../../../products/components/confirm-dialog/confirm-dialog.component';
import { Supplier } from '../../models/supplier.model';
import { SupplierStore } from '../../store/supplier.store';

@Component({
  selector: 'app-supplier-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, MatButtonModule, MatIconModule, DataTableComponent],
  providers: [SupplierStore],
  templateUrl: './supplier-list.component.html',
  styleUrl: './supplier-list.component.scss',
})
export class SupplierListComponent implements OnInit {
  private readonly store = inject(SupplierStore);
  private readonly router = inject(Router);
  private readonly dialog = inject(MatDialog);

  readonly suppliers$ = this.store.suppliers$;
  readonly totalCount$ = this.store.totalCount$;
  readonly loading$ = this.store.loading$;

  readonly columns: ColumnDef<Record<string, unknown>>[] = [
    { key: 'code', label: 'Code', sortable: true, width: '100px' },
    { key: 'name', label: 'Name', sortable: true },
    { key: 'contactPerson', label: 'Contact', sortable: true },
    { key: 'email', label: 'Email', sortable: false },
    { key: 'phone', label: 'Phone', sortable: false, width: '120px' },
    { key: 'city', label: 'City', sortable: true },
    { key: 'country', label: 'Country', sortable: true },
    {
      key: 'rating',
      label: 'Rating',
      sortable: true,
      align: 'right',
      formatter: (row: Record<string, unknown>) => row['rating'] != null ? `${row['rating']}/5` : '—',
    },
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
      handler: (row: Record<string, unknown>) => this.router.navigate(['/suppliers', row['id']]),
    },
    {
      label: 'Edit',
      icon: 'edit',
      color: 'primary',
      handler: (row: Record<string, unknown>) => this.router.navigate(['/suppliers', row['id'], 'edit']),
    },
    {
      label: 'Delete',
      icon: 'delete',
      color: 'warn',
      handler: (row: Record<string, unknown>) => this.onDelete(row as unknown as Supplier),
    },
  ];

  ngOnInit(): void {
    this.store.loadSuppliers();
  }

  onStateChange(state: DataTableState): void {
    this.store.setPage({ pageIndex: state.pageIndex + 1, pageSize: state.pageSize });
    this.store.setSort({ sortColumn: state.sortColumn, sortDirection: state.sortDirection });
    if (state.searchTerm !== undefined) {
      this.store.setSearch(state.searchTerm);
    }
    this.store.loadSuppliers();
  }

  onAddSupplier(): void {
    this.router.navigate(['/suppliers', 'new']);
  }

  private onDelete(row: Supplier): void {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: 'Delete Supplier',
        message: `Are you sure you want to delete "${row.name}" (${row.code})?`,
        confirmText: 'Delete',
        confirmColor: 'warn',
      } as ConfirmDialogData,
    });

    dialogRef.afterClosed().subscribe((confirmed) => {
      if (confirmed) {
        this.store.deleteSupplier(row.id);
      }
    });
  }
}
