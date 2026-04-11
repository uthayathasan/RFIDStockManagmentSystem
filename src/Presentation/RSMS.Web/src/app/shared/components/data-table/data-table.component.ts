import {
  ChangeDetectionStrategy,
  Component,
  EventEmitter,
  Input,
  Output,
  computed,
  inject,
  signal,
} from '@angular/core';
import { CommonModule, DatePipe, DecimalPipe, CurrencyPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatSortModule, Sort } from '@angular/material/sort';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatMenuModule } from '@angular/material/menu';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatChipsModule } from '@angular/material/chips';

import { ColumnDef, DataTableState, INITIAL_STATE, RowAction } from './data-table.types';
import { ExportService } from '../../services/export.service';

@Component({
  selector: 'app-data-table',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    FormsModule,
    MatTableModule,
    MatPaginatorModule,
    MatSortModule,
    MatIconModule,
    MatButtonModule,
    MatMenuModule,
    MatCheckboxModule,
    MatFormFieldModule,
    MatInputModule,
    MatTooltipModule,
    MatProgressSpinnerModule,
    MatChipsModule,
  ],
  providers: [DatePipe, DecimalPipe, CurrencyPipe],
  templateUrl: './data-table.component.html',
  styleUrl: './data-table.component.scss',
})
export class DataTableComponent<T extends Record<string, unknown> = Record<string, unknown>> {
  private readonly datePipe = inject(DatePipe);
  private readonly numberPipe = inject(DecimalPipe);
  private readonly currencyPipe = inject(CurrencyPipe);
  private readonly exportService = inject(ExportService);

  @Input({ required: true }) columns: ColumnDef<T>[] = [];
  @Input() rows: T[] = [];
  @Input() totalCount = 0;
  @Input() loading = false;
  @Input() pageSizeOptions = [10, 20, 50, 100];
  @Input() title = '';
  @Input() exportFileName = 'export';
  @Input() showSearch = true;
  @Input() showColumnFilters = false;
  @Input() showColumnToggle = true;
  @Input() showExport = true;
  @Input() selectable = false;
  @Input() rowKey: keyof T | ((row: T) => unknown) = 'id' as keyof T;
  @Input() actions: RowAction<T>[] = [];
  @Input() emptyMessage = 'No records found';
  @Input() emptyIcon = 'inbox';

  @Output() readonly stateChange = new EventEmitter<DataTableState>();
  @Output() readonly selectionChange = new EventEmitter<T[]>();

  readonly state = signal<DataTableState>({ ...INITIAL_STATE });
  readonly hiddenColumns = signal<Set<string>>(new Set());
  readonly selected = signal<Set<unknown>>(new Set());

  readonly visibleColumns = computed(() =>
    this.columns.filter((c) => !c.hidden && !this.hiddenColumns().has(c.key)),
  );

  readonly displayedColumns = computed(() => {
    const cols = this.visibleColumns().map((c) => c.key);
    if (this.selectable) cols.unshift('__select');
    if (this.actions?.length) cols.push('__actions');
    return cols;
  });

  readonly hasFilters = computed(() => {
    const s = this.state();
    return !!s.searchTerm || Object.keys(s.columnFilters).length > 0;
  });

  onSearch(value: string): void {
    this.update({ searchTerm: value, pageIndex: 0 });
  }

  onColumnFilter(key: string, value: string): void {
    const filters = { ...this.state().columnFilters };
    if (value?.trim()) {
      filters[key] = value.trim();
    } else {
      delete filters[key];
    }
    this.update({ columnFilters: filters, pageIndex: 0 });
  }

  onSortChange(sort: Sort): void {
    this.update({
      sortColumn: sort.direction ? sort.active : undefined,
      sortDirection: (sort.direction || undefined) as 'asc' | 'desc' | undefined,
    });
  }

  onPageChange(event: PageEvent): void {
    this.update({ pageIndex: event.pageIndex, pageSize: event.pageSize });
  }

  toggleColumn(key: string): void {
    const next = new Set(this.hiddenColumns());
    if (next.has(key)) {
      next.delete(key);
    } else {
      next.add(key);
    }
    this.hiddenColumns.set(next);
  }

  isColumnHidden(key: string): boolean {
    return this.hiddenColumns().has(key);
  }

  clearFilters(): void {
    this.update({ searchTerm: '', columnFilters: {}, pageIndex: 0 });
  }

  exportToCsv(): void {
    this.exportService.exportToCsv(this.exportFileName, this.visibleColumns(), this.rows);
  }

  exportToExcel(): void {
    this.exportService.exportToExcel(this.exportFileName, this.visibleColumns(), this.rows);
  }

  toggleAll(checked: boolean): void {
    const next = new Set<unknown>();
    if (checked) {
      for (const row of this.rows) {
        next.add(this.keyOf(row));
      }
    }
    this.selected.set(next);
    this.emitSelection();
  }

  toggleRow(row: T, checked: boolean): void {
    const next = new Set(this.selected());
    const key = this.keyOf(row);
    if (checked) {
      next.add(key);
    } else {
      next.delete(key);
    }
    this.selected.set(next);
    this.emitSelection();
  }

  isSelected(row: T): boolean {
    return this.selected().has(this.keyOf(row));
  }

  isAllSelected(): boolean {
    return this.rows.length > 0 && this.rows.every((r) => this.isSelected(r));
  }

  isIndeterminate(): boolean {
    const count = this.selected().size;
    return count > 0 && count < this.rows.length;
  }

  formatCell(row: T, column: ColumnDef<T>): string {
    if (column.formatter) return column.formatter(row);
    const raw = row[column.key as keyof T];
    if (raw === null || raw === undefined) return '';
    switch (column.format) {
      case 'date':
        return this.datePipe.transform(raw as string | Date, 'mediumDate') ?? '';
      case 'datetime':
        return this.datePipe.transform(raw as string | Date, 'medium') ?? '';
      case 'number':
        return this.numberPipe.transform(raw as number, '1.0-2') ?? '';
      case 'currency':
        return this.currencyPipe.transform(raw as number, 'GBP', 'symbol', '1.2-2') ?? '';
      case 'boolean':
        return raw ? 'Yes' : 'No';
      default:
        return String(raw);
    }
  }

  badgeClass(row: T, column: ColumnDef<T>): string {
    const color = column.badgeColor?.(row) ?? 'muted';
    return `badge badge-${color}`;
  }

  trackByColumn = (_: number, column: ColumnDef<T>) => column.key;
  trackByRow = (_: number, row: T) => this.keyOf(row);

  private keyOf(row: T): unknown {
    return typeof this.rowKey === 'function' ? this.rowKey(row) : row[this.rowKey];
  }

  private emitSelection(): void {
    const keys = this.selected();
    this.selectionChange.emit(this.rows.filter((r) => keys.has(this.keyOf(r))));
  }

  private update(patch: Partial<DataTableState>): void {
    this.state.update((prev) => ({ ...prev, ...patch }));
    this.stateChange.emit(this.state());
  }
}
