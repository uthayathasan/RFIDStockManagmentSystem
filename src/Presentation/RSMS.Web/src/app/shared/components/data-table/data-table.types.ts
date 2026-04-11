export type ColumnAlign = 'left' | 'center' | 'right';
export type ColumnFormat = 'text' | 'number' | 'currency' | 'date' | 'datetime' | 'badge' | 'boolean';

export interface ColumnDef<T = unknown> {
  key: string;
  label: string;
  sortable?: boolean;
  filterable?: boolean;
  hidden?: boolean;
  width?: string;
  align?: ColumnAlign;
  format?: ColumnFormat;
  formatter?: (row: T) => string;
  badgeColor?: (row: T) => 'primary' | 'accent' | 'warn' | 'success' | 'warning' | 'info' | 'muted';
}

export interface RowAction<T = unknown> {
  label: string;
  icon: string;
  color?: 'primary' | 'accent' | 'warn';
  disabled?: (row: T) => boolean;
  hidden?: (row: T) => boolean;
  handler: (row: T) => void;
}

export interface DataTableState {
  pageIndex: number;
  pageSize: number;
  sortColumn?: string;
  sortDirection?: 'asc' | 'desc';
  searchTerm?: string;
  columnFilters: Record<string, string>;
}

export const INITIAL_STATE: DataTableState = {
  pageIndex: 0,
  pageSize: 20,
  sortColumn: undefined,
  sortDirection: undefined,
  searchTerm: '',
  columnFilters: {},
};
