import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../../environments/environment';
import { PaginatedList } from '../../../core/models/pagination.model';
import {
  RfidTag, RfidReader, TagRead, TagLocation, ReaderStatusInfo, PingResult,
  BulkRegisterResult, IngestResult,
  RegisterTagRequest, BulkRegisterTagsRequest, AssignTagRequest, DeactivateTagRequest,
  CreateReaderRequest, UpdateReaderRequest,
} from '../models/rfid.model';

@Injectable({ providedIn: 'root' })
export class RfidService {
  private readonly http = inject(HttpClient);
  private readonly tagsUrl = `${environment.apiUrl}/rfid/tags`;
  private readonly readersUrl = `${environment.apiUrl}/rfid/readers`;
  private readonly readsUrl = `${environment.apiUrl}/rfid/reads`;

  // ── Tags ─────────────────────────────────────────────

  getTags(params: {
    pageIndex?: number;
    pageSize?: number;
    sortColumn?: string;
    sortDirection?: string;
    searchTerm?: string;
    status?: number;
    tagType?: number;
    productId?: number;
  }): Observable<PaginatedList<RfidTag>> {
    let httpParams = new HttpParams();
    if (params.pageIndex != null) httpParams = httpParams.set('pageIndex', params.pageIndex);
    if (params.pageSize != null) httpParams = httpParams.set('pageSize', params.pageSize);
    if (params.sortColumn) httpParams = httpParams.set('sortColumn', params.sortColumn);
    if (params.sortDirection) httpParams = httpParams.set('sortDirection', params.sortDirection);
    if (params.searchTerm) httpParams = httpParams.set('searchTerm', params.searchTerm);
    if (params.status != null) httpParams = httpParams.set('status', params.status);
    if (params.tagType != null) httpParams = httpParams.set('tagType', params.tagType);
    if (params.productId != null) httpParams = httpParams.set('productId', params.productId);

    return this.http.get<PaginatedList<RfidTag>>(this.tagsUrl, { params: httpParams });
  }

  getTagByEpc(epc: string): Observable<RfidTag> {
    return this.http.get<RfidTag>(`${this.tagsUrl}/${encodeURIComponent(epc)}`);
  }

  locateTag(epc: string): Observable<TagLocation> {
    return this.http.get<TagLocation>(`${this.tagsUrl}/${encodeURIComponent(epc)}/locate`);
  }

  registerTag(request: RegisterTagRequest): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(this.tagsUrl, request);
  }

  bulkRegisterTags(request: BulkRegisterTagsRequest): Observable<BulkRegisterResult> {
    return this.http.post<BulkRegisterResult>(`${this.tagsUrl}/bulk-register`, request);
  }

  assignTag(request: AssignTagRequest): Observable<void> {
    return this.http.post<void>(`${this.tagsUrl}/assign`, request);
  }

  deactivateTag(request: DeactivateTagRequest): Observable<void> {
    return this.http.post<void>(`${this.tagsUrl}/deactivate`, request);
  }

  // ── Readers ──────────────────────────────────────────

  getReaders(params: {
    pageIndex?: number;
    pageSize?: number;
    sortColumn?: string;
    sortDirection?: string;
    searchTerm?: string;
    warehouseId?: number;
    status?: number;
  }): Observable<PaginatedList<RfidReader>> {
    let httpParams = new HttpParams();
    if (params.pageIndex != null) httpParams = httpParams.set('pageIndex', params.pageIndex);
    if (params.pageSize != null) httpParams = httpParams.set('pageSize', params.pageSize);
    if (params.sortColumn) httpParams = httpParams.set('sortColumn', params.sortColumn);
    if (params.sortDirection) httpParams = httpParams.set('sortDirection', params.sortDirection);
    if (params.searchTerm) httpParams = httpParams.set('searchTerm', params.searchTerm);
    if (params.warehouseId != null) httpParams = httpParams.set('warehouseId', params.warehouseId);
    if (params.status != null) httpParams = httpParams.set('status', params.status);

    return this.http.get<PaginatedList<RfidReader>>(this.readersUrl, { params: httpParams });
  }

  getReaderById(id: number): Observable<RfidReader> {
    return this.http.get<RfidReader>(`${this.readersUrl}/${id}`);
  }

  getReaderStatus(id: number): Observable<ReaderStatusInfo> {
    return this.http.get<ReaderStatusInfo>(`${this.readersUrl}/${id}/status`);
  }

  createReader(request: CreateReaderRequest): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(this.readersUrl, request);
  }

  updateReader(id: number, request: UpdateReaderRequest): Observable<void> {
    return this.http.put<void>(`${this.readersUrl}/${id}`, request);
  }

  deleteReader(id: number): Observable<void> {
    return this.http.delete<void>(`${this.readersUrl}/${id}`);
  }

  pingReader(id: number): Observable<PingResult> {
    return this.http.post<PingResult>(`${this.readersUrl}/${id}/ping`, {});
  }

  // ── Tag Reads ────────────────────────────────────────

  getTagReads(params: {
    pageIndex?: number;
    pageSize?: number;
    searchTerm?: string;
    readerId?: number;
    sortColumn?: string;
    sortDirection?: string;
  }): Observable<PaginatedList<TagRead>> {
    let httpParams = new HttpParams();
    if (params.pageIndex != null) httpParams = httpParams.set('pageIndex', params.pageIndex);
    if (params.pageSize != null) httpParams = httpParams.set('pageSize', params.pageSize);
    if (params.searchTerm) httpParams = httpParams.set('searchTerm', params.searchTerm);
    if (params.readerId != null) httpParams = httpParams.set('readerId', params.readerId);
    if (params.sortColumn) httpParams = httpParams.set('sortColumn', params.sortColumn);
    if (params.sortDirection) httpParams = httpParams.set('sortDirection', params.sortDirection);

    return this.http.get<PaginatedList<TagRead>>(this.readsUrl, { params: httpParams });
  }
}
