import { ChangeDetectionStrategy, Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatDialog } from '@angular/material/dialog';
import { FormsModule } from '@angular/forms';

import { DataTableComponent } from '../../../../shared/components/data-table/data-table.component';
import { ColumnDef, DataTableState, RowAction } from '../../../../shared/components/data-table/data-table.types';
import { Product, ProductCategory } from '../../models/product.model';
import { ProductStore } from '../../store/product.store';
import { ConfirmDialogComponent, ConfirmDialogData } from '../confirm-dialog/confirm-dialog.component';

@Component({
  selector: 'app-product-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    FormsModule,
    MatButtonModule,
    MatIconModule,
    MatSelectModule,
    MatFormFieldModule,
    DataTableComponent,
  ],
  providers: [ProductStore],
  templateUrl: './product-list.component.html',
  styleUrl: './product-list.component.scss',
})
export class ProductListComponent implements OnInit {
  private readonly store = inject(ProductStore);
  private readonly router = inject(Router);
  private readonly dialog = inject(MatDialog);

  readonly products$ = this.store.products$;
  readonly totalCount$ = this.store.totalCount$;
  readonly loading$ = this.store.loading$;
  readonly categories$ = this.store.categories$;

  selectedCategory: number | undefined;

  readonly columns: ColumnDef<Record<string, unknown>>[] = [
    { key: 'sku', label: 'SKU', sortable: true, width: '120px' },
    { key: 'name', label: 'Name', sortable: true },
    { key: 'categoryName', label: 'Category', sortable: false },
    { key: 'brand', label: 'Brand', sortable: true },
    { key: 'unitPrice', label: 'Unit Price', sortable: true, format: 'currency', align: 'right' },
    { key: 'costPrice', label: 'Cost Price', sortable: true, format: 'currency', align: 'right' },
    { key: 'reorderLevel', label: 'Reorder Level', sortable: false, align: 'right', format: 'number' },
    {
      key: 'isActive',
      label: 'Status',
      sortable: true,
      format: 'badge',
      formatter: (row: Record<string, unknown>) => (row['isActive'] ? 'Active' : 'Inactive'),
      badgeColor: (row: Record<string, unknown>) => (row['isActive'] ? 'success' : 'muted'),
    },
    { key: 'createdAt', label: 'Created', sortable: true, format: 'date', hidden: true },
  ];

  readonly actions: RowAction<Record<string, unknown>>[] = [
    {
      label: 'View',
      icon: 'visibility',
      handler: (row: Record<string, unknown>) => this.router.navigate(['/products', row['id']]),
    },
    {
      label: 'Edit',
      icon: 'edit',
      color: 'primary',
      handler: (row: Record<string, unknown>) => this.router.navigate(['/products', row['id'], 'edit']),
    },
    {
      label: 'Delete',
      icon: 'delete',
      color: 'warn',
      handler: (row: Record<string, unknown>) => this.onDelete(row as unknown as Product),
    },
  ];

  ngOnInit(): void {
    this.store.loadProducts();
    this.store.loadCategories();
  }

  onStateChange(state: DataTableState): void {
    this.store.setPage({ pageIndex: state.pageIndex + 1, pageSize: state.pageSize });
    this.store.setSort({ sortColumn: state.sortColumn, sortDirection: state.sortDirection });
    if (state.searchTerm !== undefined) {
      this.store.setSearch(state.searchTerm);
    }
    this.store.loadProducts();
  }

  onCategoryChange(categoryId: number | undefined): void {
    this.selectedCategory = categoryId;
    this.store.setCategoryFilter(categoryId);
    this.store.loadProducts();
  }

  onAddProduct(): void {
    this.router.navigate(['/products', 'new']);
  }

  private onDelete(row: Product): void {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: 'Delete Product',
        message: `Are you sure you want to delete "${row['name']}" (${row['sku']})?`,
        confirmText: 'Delete',
        confirmColor: 'warn',
      } as ConfirmDialogData,
    });

    dialogRef.afterClosed().subscribe((confirmed) => {
      if (confirmed) {
        this.store.deleteProduct(row['id'] as number);
      }
    });
  }

  flattenCategories(categories: ProductCategory[]): { id: number; name: string; level: number }[] {
    const result: { id: number; name: string; level: number }[] = [];
    const flatten = (cats: ProductCategory[], level: number) => {
      for (const cat of cats) {
        result.push({ id: cat.id, name: cat.name, level });
        if (cat.subCategories?.length) {
          flatten(cat.subCategories, level + 1);
        }
      }
    };
    flatten(categories, 0);
    return result;
  }
}
