import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import {
  Dsp,
  PagedResult,
  ProblemDetails,
  TrackDetail,
  TrackStatus,
  TrackSummary,
} from './models';

export interface TrackFilters {
  status?: TrackStatus | '';
  genre?: string;
  artistId?: number;
  page?: number;
  pageSize?: number;
}

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly http = inject(HttpClient);

  getTracks(filters: TrackFilters): Observable<PagedResult<TrackSummary>> {
    let params = new HttpParams();
    for (const [key, value] of Object.entries(filters)) {
      if (value !== undefined && value !== null && value !== '') params = params.set(key, String(value));
    }
    return this.http.get<PagedResult<TrackSummary>>('/api/tracks', { params });
  }

  getTrack(id: number): Observable<TrackDetail> {
    return this.http.get<TrackDetail>(`/api/tracks/${id}`);
  }

  getDsps(): Observable<Dsp[]> {
    return this.http.get<Dsp[]>('/api/dsps');
  }

  distribute(id: number, dspIds: number[]): Observable<TrackDetail> {
    return this.http.post<TrackDetail>(`/api/tracks/${id}/distribute`, { dspIds });
  }

  updateStatus(id: number, status: TrackStatus): Observable<TrackDetail> {
    return this.http.patch<TrackDetail>(`/api/tracks/${id}/status`, { status });
  }
}

/** Turns an HTTP error (ideally RFC 7807 problem details) into a readable message. */
export function describeError(err: unknown): string {
  if (!(err instanceof HttpErrorResponse)) return 'Unexpected error.';
  if (err.status === 0) return 'Cannot reach the API. Is the backend running on http://localhost:5015?';
  if (err.status === 401) return 'Please sign in to do that.';
  if (err.status === 429) return 'Too many attempts. Wait a minute and try again.';

  const problem = err.error as ProblemDetails | null;
  if (problem?.errors) {
    return Object.values(problem.errors).flat().join(' ');
  }
  return problem?.detail ?? problem?.title ?? `Request failed (${err.status}).`;
}
