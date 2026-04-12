import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../../environments/environment';
import { PaginatedList } from '../../../core/models/pagination.model';
import {
  Warehouse, CreateWarehouseRequest, UpdateWarehouseRequest,
  Zone, CreateZoneRequest, UpdateZoneRequest,
  Location, CreateLocationRequest, UpdateLocationRequest,
} from '../models/warehouse.model';

@Injectable({ providedIn: 'root' })
export class WarehouseService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/warehouses`;

  // ── Warehouses ───────────────────────────────────────────

  getAll(params: {
    pageIndex?: number;
    pageSize?: number;
    sortColumn?: string;
    sortDirection?: string;
    searchTerm?: string;
    isActive?: boolean;
  }): Observable<PaginatedList<Warehouse>> {
    let httpParams = new HttpParams();

    if (params.pageIndex != null) httpParams = httpParams.set('pageIndex', params.pageIndex);
    if (params.pageSize != null) httpParams = httpParams.set('pageSize', params.pageSize);
    if (params.sortColumn) httpParams = httpParams.set('sortColumn', params.sortColumn);
    if (params.sortDirection) httpParams = httpParams.set('sortDirection', params.sortDirection);
    if (params.searchTerm) httpParams = httpParams.set('searchTerm', params.searchTerm);
    if (params.isActive != null) httpParams = httpParams.set('isActive', params.isActive);

    return this.http.get<PaginatedList<Warehouse>>(this.baseUrl, { params: httpParams });
  }

  getById(id: number): Observable<Warehouse> {
    return this.http.get<Warehouse>(`${this.baseUrl}/${id}`);
  }

  create(request: CreateWarehouseRequest): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(this.baseUrl, request);
  }

  update(id: number, request: UpdateWarehouseRequest): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, request);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

  // ── Zones ────────────────────────────────────────────────

  getZones(warehouseId: number): Observable<Zone[]> {
    return this.http.get<Zone[]>(`${this.baseUrl}/${warehouseId}/zones`);
  }

  createZone(warehouseId: number, request: CreateZoneRequest): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(`${this.baseUrl}/${warehouseId}/zones`, request);
  }

  updateZone(warehouseId: number, zoneId: number, request: UpdateZoneRequest): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${warehouseId}/zones/${zoneId}`, request);
  }

  deleteZone(warehouseId: number, zoneId: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${warehouseId}/zones/${zoneId}`);
  }

  // ── Locations ────────────────────────────────────────────

  getLocations(warehouseId: number, zoneId: number): Observable<Location[]> {
    return this.http.get<Location[]>(`${this.baseUrl}/${warehouseId}/zones/${zoneId}/locations`);
  }

  createLocation(warehouseId: number, zoneId: number, request: CreateLocationRequest): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(`${this.baseUrl}/${warehouseId}/zones/${zoneId}/locations`, request);
  }

  updateLocation(warehouseId: number, zoneId: number, locationId: number, request: UpdateLocationRequest): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${warehouseId}/zones/${zoneId}/locations/${locationId}`, request);
  }

  deleteLocation(warehouseId: number, zoneId: number, locationId: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${warehouseId}/zones/${zoneId}/locations/${locationId}`);
  }
}
