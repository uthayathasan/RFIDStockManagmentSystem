import { Injectable, inject } from '@angular/core';
import { ComponentStore } from '@ngrx/component-store';
import { tapResponse } from '@ngrx/operators';
import { Observable, switchMap, tap } from 'rxjs';

import { PaginatedList } from '../../../core/models/pagination.model';
import { NotificationService } from '../../../core/services/notification.service';
import { RfidReader } from '../models/rfid.model';
import { RfidService } from '../services/rfid.service';

export interface RfidReaderState {
  readers: RfidReader[];
  totalCount: number;
  loading: boolean;
  error: string | null;
  pageIndex: number;
  pageSize: number;
  sortColumn?: string;
  sortDirection?: string;
  searchTerm?: string;
  warehouseFilter?: number;
  statusFilter?: number;
}

const initialState: RfidReaderState = {
  readers: [],
  totalCount: 0,
  loading: false,
  error: null,
  pageIndex: 1,
  pageSize: 20,
};

@Injectable()
export class RfidReaderStore extends ComponentStore<RfidReaderState> {
  private readonly rfidService = inject(RfidService);
  private readonly notification = inject(NotificationService);

  readonly readers$ = this.select((s) => s.readers);
  readonly totalCount$ = this.select((s) => s.totalCount);
  readonly loading$ = this.select((s) => s.loading);

  constructor() {
    super(initialState);
  }

  readonly setPage = this.updater((state, params: { pageIndex: number; pageSize: number }) => ({
    ...state,
    pageIndex: params.pageIndex,
    pageSize: params.pageSize,
  }));

  readonly setSort = this.updater((state, params: { sortColumn?: string; sortDirection?: string }) => ({
    ...state,
    sortColumn: params.sortColumn,
    sortDirection: params.sortDirection,
  }));

  readonly setSearch = this.updater((state, searchTerm: string) => ({
    ...state,
    searchTerm,
    pageIndex: 1,
  }));

  readonly loadReaders = this.effect<void>(
    (trigger$) =>
      trigger$.pipe(
        tap(() => this.patchState({ loading: true, error: null })),
        switchMap(() => {
          const state = this.get();
          return this.rfidService
            .getReaders({
              pageIndex: state.pageIndex,
              pageSize: state.pageSize,
              sortColumn: state.sortColumn,
              sortDirection: state.sortDirection,
              searchTerm: state.searchTerm,
              warehouseId: state.warehouseFilter,
              status: state.statusFilter,
            })
            .pipe(
              tapResponse(
                (result: PaginatedList<RfidReader>) => {
                  this.patchState({
                    readers: result.items,
                    totalCount: result.totalCount,
                    loading: false,
                  });
                },
                (error: Error) => {
                  this.patchState({ loading: false, error: error.message });
                  this.notification.error('Failed to load readers');
                },
              ),
            );
        }),
      ),
  );

  readonly deleteReader = this.effect<number>(
    (id$: Observable<number>) =>
      id$.pipe(
        switchMap((id) =>
          this.rfidService.deleteReader(id).pipe(
            tapResponse(
              () => {
                this.notification.success('Reader deleted successfully');
                this.loadReaders();
              },
              () => {
                this.notification.error('Failed to delete reader');
              },
            ),
          ),
        ),
      ),
  );
}
