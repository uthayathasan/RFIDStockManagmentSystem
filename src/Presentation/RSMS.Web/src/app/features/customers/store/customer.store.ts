import { Injectable, inject } from '@angular/core';
import { ComponentStore } from '@ngrx/component-store';
import { tapResponse } from '@ngrx/operators';
import { Observable, switchMap, tap } from 'rxjs';

import { PaginatedList } from '../../../core/models/pagination.model';
import { NotificationService } from '../../../core/services/notification.service';
import { Customer } from '../models/customer.model';
import { CustomerService } from '../services/customer.service';

export interface CustomerState {
  customers: Customer[];
  totalCount: number;
  selectedCustomer: Customer | null;
  loading: boolean;
  error: string | null;
  pageIndex: number;
  pageSize: number;
  sortColumn?: string;
  sortDirection?: string;
  searchTerm?: string;
  activeFilter?: boolean;
}

const initialState: CustomerState = {
  customers: [],
  totalCount: 0,
  selectedCustomer: null,
  loading: false,
  error: null,
  pageIndex: 1,
  pageSize: 20,
};

@Injectable()
export class CustomerStore extends ComponentStore<CustomerState> {
  private readonly customerService = inject(CustomerService);
  private readonly notification = inject(NotificationService);

  readonly customers$ = this.select((s) => s.customers);
  readonly totalCount$ = this.select((s) => s.totalCount);
  readonly selectedCustomer$ = this.select((s) => s.selectedCustomer);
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

  readonly loadCustomers = this.effect<void>(
    (trigger$) =>
      trigger$.pipe(
        tap(() => this.patchState({ loading: true, error: null })),
        switchMap(() => {
          const state = this.get();
          return this.customerService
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
                (result: PaginatedList<Customer>) => {
                  this.patchState({
                    customers: result.items,
                    totalCount: result.totalCount,
                    loading: false,
                  });
                },
                (error: Error) => {
                  this.patchState({ loading: false, error: error.message });
                  this.notification.error('Failed to load customers');
                },
              ),
            );
        }),
      ),
  );

  readonly loadCustomer = this.effect<number>(
    (id$: Observable<number>) =>
      id$.pipe(
        tap(() => this.patchState({ loading: true, error: null })),
        switchMap((id) =>
          this.customerService.getById(id).pipe(
            tapResponse(
              (customer: Customer) => {
                this.patchState({ selectedCustomer: customer, loading: false });
              },
              (error: Error) => {
                this.patchState({ loading: false, error: error.message });
                this.notification.error('Failed to load customer');
              },
            ),
          ),
        ),
      ),
  );

  readonly deleteCustomer = this.effect<number>(
    (id$: Observable<number>) =>
      id$.pipe(
        switchMap((id) =>
          this.customerService.delete(id).pipe(
            tapResponse(
              () => {
                this.notification.success('Customer deleted successfully');
                this.loadCustomers();
              },
              (error: Error) => {
                this.notification.error('Failed to delete customer');
              },
            ),
          ),
        ),
      ),
  );
}
