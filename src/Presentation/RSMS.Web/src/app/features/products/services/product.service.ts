import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../../environments/environment';
import { PaginatedList } from '../../../core/models/pagination.model';
import {
  Product,
  CreateProductRequest,
  UpdateProductRequest,
  ProductStockLevel,
  ProductCategory,
} from '../models/product.model';

@Injectable({ providedIn: 'root' })
export class ProductService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/products`;

  getAll(params: {
    pageIndex?: number;
    pageSize?: number;
    sortColumn?: string;
    sortDirection?: string;
    searchTerm?: string;
    categoryId?: number;
    isActive?: boolean;
  }): Observable<PaginatedList<Product>> {
    let httpParams = new HttpParams();

    if (params.pageIndex != null) httpParams = httpParams.set('pageIndex', params.pageIndex);
    if (params.pageSize != null) httpParams = httpParams.set('pageSize', params.pageSize);
    if (params.sortColumn) httpParams = httpParams.set('sortColumn', params.sortColumn);
    if (params.sortDirection) httpParams = httpParams.set('sortDirection', params.sortDirection);
    if (params.searchTerm) httpParams = httpParams.set('searchTerm', params.searchTerm);
    if (params.categoryId != null) httpParams = httpParams.set('categoryId', params.categoryId);
    if (params.isActive != null) httpParams = httpParams.set('isActive', params.isActive);

    return this.http.get<PaginatedList<Product>>(this.baseUrl, { params: httpParams });
  }

  getById(id: number): Observable<Product> {
    return this.http.get<Product>(`${this.baseUrl}/${id}`);
  }

  search(term: string): Observable<Product[]> {
    return this.http.get<Product[]>(`${this.baseUrl}/search`, {
      params: new HttpParams().set('term', term),
    });
  }

  getStockLevels(productId: number): Observable<ProductStockLevel[]> {
    return this.http.get<ProductStockLevel[]>(`${this.baseUrl}/${productId}/stock-levels`);
  }

  create(request: CreateProductRequest): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(this.baseUrl, request);
  }

  update(id: number, request: UpdateProductRequest): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, request);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

  getCategories(): Observable<ProductCategory[]> {
    return this.http.get<ProductCategory[]>(`${this.baseUrl}/categories`);
  }

  createCategory(request: { code: string; name: string; parentCategoryId?: number }): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(`${this.baseUrl}/categories`, request);
  }

  updateCategory(id: number, request: { code: string; name: string; parentCategoryId?: number }): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/categories/${id}`, request);
  }

  deleteCategory(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/categories/${id}`);
  }
}
