import { Injectable, inject } from '@angular/core';
import { ComponentStore } from '@ngrx/component-store';
import { tapResponse } from '@ngrx/operators';
import { Observable, switchMap, tap } from 'rxjs';

import { PaginatedList } from '../../../core/models/pagination.model';
import { NotificationService } from '../../../core/services/notification.service';
import { Product, ProductCategory, ProductStockLevel } from '../models/product.model';
import { ProductService } from '../services/product.service';

export interface ProductState {
  products: Product[];
  totalCount: number;
  selectedProduct: Product | null;
  stockLevels: ProductStockLevel[];
  categories: ProductCategory[];
  loading: boolean;
  error: string | null;
  pageIndex: number;
  pageSize: number;
  sortColumn?: string;
  sortDirection?: string;
  searchTerm?: string;
  categoryFilter?: number;
  activeFilter?: boolean;
}

const initialState: ProductState = {
  products: [],
  totalCount: 0,
  selectedProduct: null,
  stockLevels: [],
  categories: [],
  loading: false,
  error: null,
  pageIndex: 1,
  pageSize: 20,
};

@Injectable()
export class ProductStore extends ComponentStore<ProductState> {
  private readonly productService = inject(ProductService);
  private readonly notification = inject(NotificationService);

  // Selectors
  readonly products$ = this.select((s) => s.products);
  readonly totalCount$ = this.select((s) => s.totalCount);
  readonly selectedProduct$ = this.select((s) => s.selectedProduct);
  readonly stockLevels$ = this.select((s) => s.stockLevels);
  readonly categories$ = this.select((s) => s.categories);
  readonly loading$ = this.select((s) => s.loading);
  readonly error$ = this.select((s) => s.error);

  constructor() {
    super(initialState);
  }

  // Updaters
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

  readonly setCategoryFilter = this.updater((state, categoryId: number | undefined) => ({
    ...state,
    categoryFilter: categoryId,
    pageIndex: 1,
  }));

  readonly setActiveFilter = this.updater((state, isActive: boolean | undefined) => ({
    ...state,
    activeFilter: isActive,
    pageIndex: 1,
  }));

  // Effects
  readonly loadProducts = this.effect<void>(
    (trigger$) =>
      trigger$.pipe(
        tap(() => this.patchState({ loading: true, error: null })),
        switchMap(() => {
          const state = this.get();
          return this.productService
            .getAll({
              pageIndex: state.pageIndex,
              pageSize: state.pageSize,
              sortColumn: state.sortColumn,
              sortDirection: state.sortDirection,
              searchTerm: state.searchTerm,
              categoryId: state.categoryFilter,
              isActive: state.activeFilter,
            })
            .pipe(
              tapResponse(
                (result: PaginatedList<Product>) => {
                  this.patchState({
                    products: result.items,
                    totalCount: result.totalCount,
                    loading: false,
                  });
                },
                (error: Error) => {
                  this.patchState({ loading: false, error: error.message });
                  this.notification.error('Failed to load products');
                },
              ),
            );
        }),
      ),
  );

  readonly loadProduct = this.effect<number>(
    (id$: Observable<number>) =>
      id$.pipe(
        tap(() => this.patchState({ loading: true, error: null })),
        switchMap((id) =>
          this.productService.getById(id).pipe(
            tapResponse(
              (product: Product) => {
                this.patchState({ selectedProduct: product, loading: false });
              },
              (error: Error) => {
                this.patchState({ loading: false, error: error.message });
                this.notification.error('Failed to load product');
              },
            ),
          ),
        ),
      ),
  );

  readonly loadStockLevels = this.effect<number>(
    (id$: Observable<number>) =>
      id$.pipe(
        switchMap((id) =>
          this.productService.getStockLevels(id).pipe(
            tapResponse(
              (levels: ProductStockLevel[]) => {
                this.patchState({ stockLevels: levels });
              },
              (error: Error) => {
                this.notification.error('Failed to load stock levels');
              },
            ),
          ),
        ),
      ),
  );

  readonly loadCategories = this.effect<void>(
    (trigger$) =>
      trigger$.pipe(
        switchMap(() =>
          this.productService.getCategories().pipe(
            tapResponse(
              (categories: ProductCategory[]) => {
                this.patchState({ categories });
              },
              (error: Error) => {
                this.notification.error('Failed to load categories');
              },
            ),
          ),
        ),
      ),
  );

  readonly deleteProduct = this.effect<number>(
    (id$: Observable<number>) =>
      id$.pipe(
        switchMap((id) =>
          this.productService.delete(id).pipe(
            tapResponse(
              () => {
                this.notification.success('Product deleted successfully');
                this.loadProducts();
              },
              (error: Error) => {
                this.notification.error('Failed to delete product');
              },
            ),
          ),
        ),
      ),
  );
}
