import { Injectable, inject } from '@angular/core';
import { ComponentStore } from '@ngrx/component-store';
import { tapResponse } from '@ngrx/operators';
import { Observable, switchMap, tap } from 'rxjs';

import { PaginatedList } from '../../../core/models/pagination.model';
import { NotificationService } from '../../../core/services/notification.service';
import { Supplier } from '../models/supplier.model';
import { SupplierService } from '../services/supplier.service';

export interface SupplierState {
  suppliers: Supplier[];
  totalCount: number;
  selectedSupplier: Supplier | null;
  loading: boolean;
  error: string | null;
  pageIndex: number;
  pageSize: number;
  sortColumn?: string;
  sortDirection?: string;
  searchTerm?: string;
  activeFilter?: boolean;
}

const initialState: SupplierState = {
  suppliers: [],
  totalCount: 0,
  selectedSupplier: null,
  loading: false,
  error: null,
  pageIndex: 1,
  pageSize: 20,
};

@Injectable()
export class SupplierStore extends ComponentStore<SupplierState> {
  private readonly supplierService = inject(SupplierService);
  private readonly notification = inject(NotificationService);

  readonly suppliers$ = this.select((s) => s.suppliers);
  readonly totalCount$ = this.select((s) => s.totalCount);
  readonly selectedSupplier$ = this.select((s) => s.selectedSupplier);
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

  readonly loadSuppliers = this.effect<void>(
    (trigger$) =>
      trigger$.pipe(
        tap(() => this.patchState({ loading: true, error: null })),
        switchMap(() => {
          const state = this.get();
          return this.supplierService
            .getAll({
              pageIndex: state.pageIndex,
              pageSize: state.pageSize,
              sortColumn: state.sortColumn,
              sortDirection: state.sortDirection,
              searchTerm: state.searchTerm,
              isActive: state.activeFilter,
            })
            .pipe(
              tapResponse(
                (result: PaginatedList<Supplier>) => {
                  this.patchState({
                    suppliers: result.items,
                    totalCount: result.totalCount,
                    loading: false,
                  });
                },
                (error: Error) => {
                  this.patchState({ loading: false, error: error.message });
                  this.notification.error('Failed to load suppliers');
                },
              ),
            );
        }),
      ),
  );

  readonly loadSupplier = this.effect<number>(
    (id$: Observable<number>) =>
      id$.pipe(
        tap(() => this.patchState({ loading: true, error: null })),
        switchMap((id) =>
          this.supplierService.getById(id).pipe(
            tapResponse(
              (supplier: Supplier) => {
                this.patchState({ selectedSupplier: supplier, loading: false });
              },
              (error: Error) => {
                this.patchState({ loading: false, error: error.message });
                this.notification.error('Failed to load supplier');
              },
            ),
          ),
        ),
      ),
  );

  readonly deleteSupplier = this.effect<number>(
    (id$: Observable<number>) =>
      id$.pipe(
        switchMap((id) =>
          this.supplierService.delete(id).pipe(
            tapResponse(
              () => {
                this.notification.success('Supplier deleted successfully');
                this.loadSuppliers();
              },
              (error: Error) => {
                this.notification.error('Failed to delete supplier');
              },
            ),
          ),
        ),
      ),
  );
}
