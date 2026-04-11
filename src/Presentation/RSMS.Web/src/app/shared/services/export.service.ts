import { Injectable } from '@angular/core';
import * as XLSX from 'xlsx';

import { ColumnDef } from '../components/data-table/data-table.types';

@Injectable({ providedIn: 'root' })
export class ExportService {
  exportToCsv<T>(fileName: string, columns: ColumnDef<T>[], rows: T[]): void {
    const headers = columns.map((c) => c.label);
    const body = rows.map((row) =>
      columns.map((col) => this.escapeCsv(this.cellValue(row, col))),
    );
    const csv = [headers.map((h) => this.escapeCsv(h)).join(','), ...body.map((r) => r.join(','))].join('\n');
    this.download(`${fileName}.csv`, new Blob([csv], { type: 'text/csv;charset=utf-8;' }));
  }

  exportToExcel<T>(fileName: string, columns: ColumnDef<T>[], rows: T[]): void {
    const data = rows.map((row) => {
      const obj: Record<string, unknown> = {};
      for (const col of columns) {
        obj[col.label] = this.cellValue(row, col);
      }
      return obj;
    });
    const sheet = XLSX.utils.json_to_sheet(data);
    const workbook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(workbook, sheet, 'Data');
    XLSX.writeFile(workbook, `${fileName}.xlsx`);
  }

  private cellValue<T>(row: T, column: ColumnDef<T>): unknown {
    if (column.formatter) return column.formatter(row);
    return (row as Record<string, unknown>)[column.key] ?? '';
  }

  private escapeCsv(value: unknown): string {
    if (value === null || value === undefined) return '';
    const text = String(value);
    if (/[",\n\r]/.test(text)) {
      return `"${text.replace(/"/g, '""')}"`;
    }
    return text;
  }

  private download(name: string, blob: Blob): void {
    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = name;
    link.click();
    URL.revokeObjectURL(url);
  }
}
