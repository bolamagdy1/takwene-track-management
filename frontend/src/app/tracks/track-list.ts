import { Component, computed, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { catchError, map, of, startWith, switchMap } from 'rxjs';
import { ApiService, describeError } from '../core/api.service';
import { PagedResult, TRACK_STATUSES, TrackStatus, TrackSummary } from '../core/models';
import { StatusBadge } from './status-badge';

type ListState =
  | { kind: 'loading' }
  | { kind: 'error'; message: string }
  | { kind: 'loaded'; result: PagedResult<TrackSummary> };

@Component({
  selector: 'app-track-list',
  imports: [RouterLink, StatusBadge],
  template: `
    <div class="toolbar">
      <h1>Tracks</h1>
      <label>
        Status
        <select [value]="status()" (change)="setStatus($any($event.target).value)">
          <option value="">All</option>
          @for (s of statuses; track s) {
            <option [value]="s">{{ s }}</option>
          }
        </select>
      </label>
    </div>

    @switch (state().kind) {
      @case ('loading') {
        <p class="muted">Loading tracks…</p>
      }
      @case ('error') {
        <p class="error">{{ errorMessage() }}</p>
      }
      @case ('loaded') {
        @if (tracks().length === 0) {
          <p class="muted">No tracks match this filter.</p>
        } @else {
          <table>
            <thead>
              <tr>
                <th>Title</th>
                <th>Artist</th>
                <th>Genre</th>
                <th>Release date</th>
                <th>Status</th>
              </tr>
            </thead>
            <tbody>
              @for (t of tracks(); track t.id) {
                <tr [routerLink]="['/tracks', t.id]" class="clickable">
                  <td><a [routerLink]="['/tracks', t.id]">{{ t.title }}</a></td>
                  <td>{{ t.artistName }}</td>
                  <td>{{ t.genre }}</td>
                  <td>{{ t.releaseDate }}</td>
                  <td><app-status-badge [status]="t.status" /></td>
                </tr>
              }
            </tbody>
          </table>
          <p class="muted">{{ total() }} track(s)</p>
        }
      }
    }
  `,
  styles: `
    .toolbar { display: flex; align-items: center; justify-content: space-between; gap: 1rem; }
    .clickable { cursor: pointer; }
    .clickable:hover { background: #f3f4f6; }
  `,
})
export class TrackList {
  private readonly api = inject(ApiService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  protected readonly statuses = TRACK_STATUSES;

  // The filter lives in the URL (?status=draft) so it survives reloads and can be shared.
  protected readonly status = toSignal(
    this.route.queryParamMap.pipe(map((p) => (p.get('status') ?? '') as TrackStatus | '')),
    { initialValue: '' as TrackStatus | '' },
  );

  protected readonly state = toSignal(
    this.route.queryParamMap.pipe(
      map((p) => (p.get('status') ?? '') as TrackStatus | ''),
      switchMap((status) =>
        this.api.getTracks({ status, pageSize: 100 }).pipe(
          map((result): ListState => ({ kind: 'loaded', result })),
          catchError((err) => of<ListState>({ kind: 'error', message: describeError(err) })),
          startWith<ListState>({ kind: 'loading' }),
        ),
      ),
    ),
    { initialValue: { kind: 'loading' } as ListState },
  );

  protected readonly tracks = computed(() => {
    const s = this.state();
    return s.kind === 'loaded' ? s.result.items : [];
  });
  protected readonly total = computed(() => {
    const s = this.state();
    return s.kind === 'loaded' ? s.result.totalCount : 0;
  });
  protected readonly errorMessage = computed(() => {
    const s = this.state();
    return s.kind === 'error' ? s.message : '';
  });

  setStatus(status: string): void {
    this.router.navigate([], { queryParams: { status: status || null }, queryParamsHandling: 'merge' });
  }
}
