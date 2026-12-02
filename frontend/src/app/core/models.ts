export type TrackStatus = 'draft' | 'submitted' | 'distributed';
export type DistributionStatus = 'pending' | 'live' | 'rejected';

export const TRACK_STATUSES: TrackStatus[] = ['draft', 'submitted', 'distributed'];

/** Mirrors the backend's Track.AllowedTransitions so the UI only offers valid moves. */
export const ALLOWED_TRANSITIONS: Record<TrackStatus, TrackStatus[]> = {
  draft: ['submitted'],
  submitted: ['distributed', 'draft'],
  distributed: [],
};

export interface TrackSummary {
  id: number;
  title: string;
  artistId: number;
  artistName: string;
  isrc: string;
  releaseDate: string;
  genre: string;
  status: TrackStatus;
}

export interface TrackDistribution {
  id: number;
  dspId: number;
  dspName: string;
  submittedAt: string;
  status: DistributionStatus;
}

export interface TrackDetail extends TrackSummary {
  artistCountry: string;
  distributions: TrackDistribution[];
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

export interface Dsp {
  id: number;
  name: string;
}

export interface TokenResponse {
  accessToken: string;
  tokenType: string;
  expiresAtUtc: string;
}

/** RFC 7807 problem details as returned by the API. */
export interface ProblemDetails {
  title?: string;
  detail?: string;
  status?: number;
  errors?: Record<string, string[]>;
}
