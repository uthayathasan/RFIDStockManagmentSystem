import { ChangeDetectionStrategy, Component, Injectable, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { ComponentStore } from '@ngrx/component-store';
import { tapResponse } from '@ngrx/operators';
import { switchMap, tap } from 'rxjs';

import { DataTableComponent } from '../../../../shared/components/data-table/data-table.component';
import { ColumnDef, DataTableState } from '../../../../shared/components/data-table/data-table.types';
import { PaginatedList } from '../../../../core/models/pagination.model';
import { NotificationService } from '../../../../core/services/notification.service';
import { TagRead } from '../../models/rfid.model';
import { RfidService } from '../../services/rfid.service';

interface TagReadLogState {
  reads: TagRead[];
  totalCount: number;
  loading: boolean;
  pageIndex: number;
  pageSize: number;
  searchTerm?: string;
  sortColumn?: string;
  sortDirection?: string;
}

@Injectable()
class TagReadLogStore extends ComponentStore<TagReadLogState> {
  private readonly rfidService = inject(RfidService);
  private readonly notification = inject(NotificationService);

  readonly reads$ = this.select((s) => s.reads);
  readonly totalCount$ = this.select((s) => s.totalCount);
  readonly loading$ = this.select((s) => s.loading);

  constructor() {
    super({
      reads: [],
      totalCount: 0,
      loading: false,
      pageIndex: 1,
      pageSize: 20,
    });
  }

  readonly loadReads = this.effect<void>(
    (trigger$) =>
      trigger$.pipe(
        tap(() => this.patchState({ loading: true })),
        switchMap(() => {
          const state = this.get();
          return this.rfidService
            .getTagReads({
              pageIndex: state.pageIndex,
              pageSize: state.pageSize,
              searchTerm: state.searchTerm,
              sortColumn: state.sortColumn,
              sortDirection: state.sortDirection,
            })
            .pipe(
              tapResponse(
                (result: PaginatedList<TagRead>) => {
                  this.patchState({
                    reads: result.items,
                    totalCount: result.totalCount,
                    loading: false,
                  });
                },
                () => {
                  this.patchState({ loading: false });
                  this.notification.error('Failed to load tag reads');
                },
              ),
            );
        }),
      ),
  );
}

@Component({
  selector: 'app-tag-read-log',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, MatButtonModule, MatIconModule, DataTableComponent],
  providers: [TagReadLogStore],
  templateUrl: './tag-read-log.component.html',
  styleUrl: './tag-read-log.component.scss',
})
export class TagReadLogComponent implements OnInit {
  private readonly store = inject(TagReadLogStore);

  readonly reads$ = this.store.reads$;
  readonly totalCount$ = this.store.totalCount$;
  readonly loading$ = this.store.loading$;

  readonly columns: ColumnDef<Record<string, unknown>>[] = [
    {
      key: 'scannedAt',
      label: 'Timestamp',
      sortable: true,
      formatter: (row: Record<string, unknown>) => {
        const d = row['scannedAt'] as string;
        return d ? new Date(d).toLocaleString() : '—';
      },
    },
    { key: 'epc', label: 'EPC', sortable: true },
    { key: 'readerSerialNumber', label: 'Reader', sortable: false },
    { key: 'antennaPort', label: 'Antenna', sortable: false, align: 'right' as const },
    {
      key: 'rssi',
      label: 'RSSI (dBm)',
      sortable: true,
      align: 'right' as const,
      formatter: (row: Record<string, unknown>) =>
        row['rssi'] != null ? `${row['rssi']}` : '—',
    },
  ];

  ngOnInit(): void {
    this.store.loadReads();
  }

  onStateChange(state: DataTableState): void {
    this.store.patchState({
      pageIndex: state.pageIndex + 1,
      pageSize: state.pageSize,
      sortColumn: state.sortColumn,
      sortDirection: state.sortDirection,
      searchTerm: state.searchTerm,
    });
    this.store.loadReads();
  }
}
