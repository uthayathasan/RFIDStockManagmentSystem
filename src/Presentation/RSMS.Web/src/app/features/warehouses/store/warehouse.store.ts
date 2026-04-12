import { Injectable, inject } from '@angular/core';
import { ComponentStore } from '@ngrx/component-store';
import { tapResponse } from '@ngrx/operators';
import { Observable, switchMap, tap } from 'rxjs';

import { PaginatedList } from '../../../core/models/pagination.model';
import { NotificationService } from '../../../core/services/notification.service';
import { Warehouse, Zone, Location } from '../models/warehouse.model';
import { WarehouseService } from '../services/warehouse.service';

export interface WarehouseState {
  warehouses: Warehouse[];
  totalCount: number;
  selectedWarehouse: Warehouse | null;
  zones: Zone[];
  locations: Location[];
  loading: boolean;
  error: string | null;
  pageIndex: number;
  pageSize: number;
  sortColumn?: string;
  sortDirection?: string;
  searchTerm?: string;
}

const initialState: WarehouseState = {
  warehouses: [],
  totalCount: 0,
  selectedWarehouse: null,
  zones: [],
  locations: [],
  loading: false,
  error: null,
  pageIndex: 1,
  pageSize: 20,
};

@Injectable()
export class WarehouseStore extends ComponentStore<WarehouseState> {
  private readonly warehouseService = inject(WarehouseService);
  private readonly notification = inject(NotificationService);

  readonly warehouses$ = this.select((s) => s.warehouses);
  readonly totalCount$ = this.select((s) => s.totalCount);
  readonly selectedWarehouse$ = this.select((s) => s.selectedWarehouse);
  readonly zones$ = this.select((s) => s.zones);
  readonly locations$ = this.select((s) => s.locations);
  readonly loading$ = this.select((s) => s.loading);

  constructor() {
    super(initialState);
  }

  readonly setPage = this.updater((state, params: { pageIndex: number; pageSize: number }) => ({
    ...state, pageIndex: params.pageIndex, pageSize: params.pageSize,
  }));

  readonly setSort = this.updater((state, params: { sortColumn?: string; sortDirection?: string }) => ({
    ...state, sortColumn: params.sortColumn, sortDirection: params.sortDirection,
  }));

  readonly setSearch = this.updater((state, searchTerm: string) => ({
    ...state, searchTerm, pageIndex: 1,
  }));

  readonly loadWarehouses = this.effect<void>(
    (trigger$) =>
      trigger$.pipe(
        tap(() => this.patchState({ loading: true, error: null })),
        switchMap(() => {
          const state = this.get();
          return this.warehouseService
            .getAll({
              pageIndex: state.pageIndex, pageSize: state.pageSize,
              sortColumn: state.sortColumn, sortDirection: state.sortDirection,
              searchTerm: state.searchTerm,
            })
            .pipe(
              tapResponse(
                (result: PaginatedList<Warehouse>) => {
                  this.patchState({ warehouses: result.items, totalCount: result.totalCount, loading: false });
                },
                (error: Error) => {
                  this.patchState({ loading: false, error: error.message });
                  this.notification.error('Failed to load warehouses');
                },
              ),
            );
        }),
      ),
  );

  readonly loadWarehouse = this.effect<number>(
    (id$: Observable<number>) =>
      id$.pipe(
        tap(() => this.patchState({ loading: true, error: null })),
        switchMap((id) =>
          this.warehouseService.getById(id).pipe(
            tapResponse(
              (warehouse: Warehouse) => {
                this.patchState({ selectedWarehouse: warehouse, loading: false });
              },
              (error: Error) => {
                this.patchState({ loading: false, error: error.message });
                this.notification.error('Failed to load warehouse');
              },
            ),
          ),
        ),
      ),
  );

  readonly loadZones = this.effect<number>(
    (warehouseId$: Observable<number>) =>
      warehouseId$.pipe(
        switchMap((warehouseId) =>
          this.warehouseService.getZones(warehouseId).pipe(
            tapResponse(
              (zones: Zone[]) => this.patchState({ zones }),
              (error: Error) => this.notification.error('Failed to load zones'),
            ),
          ),
        ),
      ),
  );

  readonly loadLocations = this.effect<{ warehouseId: number; zoneId: number }>(
    (params$: Observable<{ warehouseId: number; zoneId: number }>) =>
      params$.pipe(
        switchMap((params) =>
          this.warehouseService.getLocations(params.warehouseId, params.zoneId).pipe(
            tapResponse(
              (locations: Location[]) => this.patchState({ locations }),
              (error: Error) => this.notification.error('Failed to load locations'),
            ),
          ),
        ),
      ),
  );

  readonly deleteWarehouse = this.effect<number>(
    (id$: Observable<number>) =>
      id$.pipe(
        switchMap((id) =>
          this.warehouseService.delete(id).pipe(
            tapResponse(
              () => {
                this.notification.success('Warehouse deleted successfully');
                this.loadWarehouses();
              },
              (error: Error) => this.notification.error('Failed to delete warehouse'),
            ),
          ),
        ),
      ),
  );
}
