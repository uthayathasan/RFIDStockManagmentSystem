import { ChangeDetectionStrategy, Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialog } from '@angular/material/dialog';

import { DataTableComponent } from '../../../../shared/components/data-table/data-table.component';
import { ColumnDef, DataTableState, RowAction } from '../../../../shared/components/data-table/data-table.types';
import { ConfirmDialogComponent, ConfirmDialogData } from '../../../products/components/confirm-dialog/confirm-dialog.component';
import { Customer } from '../../models/customer.model';
import { CustomerStore } from '../../store/customer.store';

@Component({
  selector: 'app-customer-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, MatButtonModule, MatIconModule, DataTableComponent],
  providers: [CustomerStore],
  templateUrl: './customer-list.component.html',
  styleUrl: './customer-list.component.scss',
})
export class CustomerListComponent implements OnInit {
  private readonly store = inject(CustomerStore);
  private readonly router = inject(Router);
  private readonly dialog = inject(MatDialog);

  readonly customers$ = this.store.customers$;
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
      key: 'creditLimit',
      label: 'Credit Limit',
      sortable: true,
      format: 'currency',
      align: 'right',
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
      handler: (row: Record<string, unknown>) => this.router.navigate(['/customers', row['id']]),
    },
    {
      label: 'Edit',
      icon: 'edit',
      color: 'primary',
      handler: (row: Record<string, unknown>) => this.router.navigate(['/customers', row['id'], 'edit']),
    },
    {
      label: 'Delete',
      icon: 'delete',
      color: 'warn',
      handler: (row: Record<string, unknown>) => this.onDelete(row as unknown as Customer),
    },
  ];

  ngOnInit(): void {
    this.store.loadCustomers();
  }

  onStateChange(state: DataTableState): void {
    this.store.setPage({ pageIndex: state.pageIndex + 1, pageSize: state.pageSize });
    this.store.setSort({ sortColumn: state.sortColumn, sortDirection: state.sortDirection });
    if (state.searchTerm !== undefined) {
      this.store.setSearch(state.searchTerm);
    }
    this.store.loadCustomers();
  }

  onAddCustomer(): void {
    this.router.navigate(['/customers', 'new']);
  }

  private onDelete(row: Customer): void {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: 'Delete Customer',
        message: `Are you sure you want to delete "${row.name}" (${row.code})?`,
        confirmText: 'Delete',
        confirmColor: 'warn',
      } as ConfirmDialogData,
    });

    dialogRef.afterClosed().subscribe((confirmed) => {
      if (confirmed) {
        this.store.deleteCustomer(row.id);
      }
    });
  }
}
