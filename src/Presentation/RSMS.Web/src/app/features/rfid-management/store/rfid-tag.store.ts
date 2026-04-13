import { Injectable, inject } from '@angular/core';
import { ComponentStore } from '@ngrx/component-store';
import { tapResponse } from '@ngrx/operators';
import { Observable, switchMap, tap } from 'rxjs';

import { PaginatedList } from '../../../core/models/pagination.model';
import { NotificationService } from '../../../core/services/notification.service';
import { RfidTag } from '../models/rfid.model';
import { RfidService } from '../services/rfid.service';

export interface RfidTagState {
  tags: RfidTag[];
  totalCount: number;
  loading: boolean;
  error: string | null;
  pageIndex: number;
  pageSize: number;
  sortColumn?: string;
  sortDirection?: string;
  searchTerm?: string;
  statusFilter?: number;
  tagTypeFilter?: number;
}

const initialState: RfidTagState = {
  tags: [],
  totalCount: 0,
  loading: false,
  error: null,
  pageIndex: 1,
  pageSize: 20,
};

@Injectable()
export class RfidTagStore extends ComponentStore<RfidTagState> {
  private readonly rfidService = inject(RfidService);
  private readonly notification = inject(NotificationService);

  readonly tags$ = this.select((s) => s.tags);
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

  readonly loadTags = this.effect<void>(
    (trigger$) =>
      trigger$.pipe(
        tap(() => this.patchState({ loading: true, error: null })),
        switchMap(() => {
          const state = this.get();
          return this.rfidService
            .getTags({
              pageIndex: state.pageIndex,
              pageSize: state.pageSize,
              sortColumn: state.sortColumn,
              sortDirection: state.sortDirection,
              searchTerm: state.searchTerm,
              status: state.statusFilter,
              tagType: state.tagTypeFilter,
            })
            .pipe(
              tapResponse(
                (result: PaginatedList<RfidTag>) => {
                  this.patchState({
                    tags: result.items,
                    totalCount: result.totalCount,
                    loading: false,
                  });
                },
                (error: Error) => {
                  this.patchState({ loading: false, error: error.message });
                  this.notification.error('Failed to load tags');
                },
              ),
            );
        }),
      ),
  );
}
