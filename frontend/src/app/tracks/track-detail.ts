import { DatePipe } from '@angular/common';
import { Component, computed, inject, input, signal } from '@angular/core';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { catchError, of, switchMap } from 'rxjs';
import { ApiService, describeError } from '../core/api.service';
import { AuthService } from '../core/auth.service';
import { ALLOWED_TRANSITIONS, Dsp, TrackDetail as Track, TrackStatus } from '../core/models';
import { StatusBadge } from './status-badge';

@Component({
  selector: 'app-track-detail',
  imports: [RouterLink, StatusBadge, DatePipe],
  template: `
    <p><a routerLink="/tracks">← Back to tracks</a></p>

    @if (loadError()) {
      <p class="error">{{ loadError() }}</p>
    } @else if (!track()) {
      <p class="muted">Loading track…</p>
    } @else {
      @let t = track()!;
      <h1>{{ t.title }} <app-status-badge [status]="t.status" /></h1>

      <dl class="info">
        <dt>Artist</dt><dd>{{ t.artistName }} ({{ t.artistCountry }})</dd>
        <dt>ISRC</dt><dd><code>{{ t.isrc }}</code></dd>
        <dt>Genre</dt><dd>{{ t.genre }}</dd>
        <dt>Release date</dt><dd>{{ t.releaseDate }}</dd>
      </dl>

      <h2>DSP distribution</h2>
      @if (t.distributions.length === 0) {
        <p class="muted">This track hasn't been submitted to any DSP yet.</p>
      } @else {
        <table>
          <thead>
            <tr><th>DSP</th><th>Submitted</th><th>Status</th></tr>
          </thead>
          <tbody>
            @for (d of t.distributions; track d.id) {
              <tr>
                <td>{{ d.dspName }}</td>
                <td>{{ d.submittedAt | date: 'medium' }}</td>
                <td><app-status-badge [status]="d.status" /></td>
              </tr>
            }
          </tbody>
        </table>
      }

      <section class="actions">
        <h2>Actions</h2>
        @if (!auth.isLoggedIn()) {
          <p class="muted">Sign in (top right) to distribute this track or change its status.</p>
        } @else {
          @if (availableDsps().length > 0 && t.status !== 'distributed') {
            <fieldset>
              <legend>Submit to DSPs</legend>
              @for (dsp of availableDsps(); track dsp.id) {
                <label class="check">
                  <input type="checkbox" [checked]="selected().has(dsp.id)" (change)="toggle(dsp.id)" />
                  {{ dsp.name }}
                </label>
              }
              <button type="button" (click)="distribute()" [disabled]="busy() || selected().size === 0">
                Distribute
              </button>
            </fieldset>
          }

          @if (transitions().length > 0) {
            <fieldset>
              <legend>Change status</legend>
              @for (s of transitions(); track s) {
                <button type="button" (click)="changeStatus(s)" [disabled]="busy()">Mark as {{ s }}</button>
              }
            </fieldset>
          }
        }
        @if (actionError()) {
          <p class="error">{{ actionError() }}</p>
        }
      </section>
    }
  `,
  styles: `
    h1 { display: flex; align-items: center; gap: 0.75rem; }
    .info { display: grid; grid-template-columns: max-content 1fr; gap: 0.35rem 1.5rem; }
    .info dt { font-weight: 600; color: #4b5563; }
    .info dd { margin: 0; }
    fieldset { border: 1px solid #e5e7eb; border-radius: 6px; margin-bottom: 1rem; display: flex; gap: 0.75rem; align-items: center; flex-wrap: wrap; }
    .check { display: inline-flex; gap: 0.3rem; align-items: center; }
  `,
})
export class TrackDetail {
  private readonly api = inject(ApiService);
  protected readonly auth = inject(AuthService);

  /** Bound from the :id route parameter (withComponentInputBinding). */
  readonly id = input.required<string>();

  protected readonly track = signal<Track | null>(null);
  protected readonly loadError = signal('');
  protected readonly actionError = signal('');
  protected readonly busy = signal(false);
  protected readonly selected = signal(new Set<number>());

  private readonly dsps = toSignal(this.api.getDsps().pipe(catchError(() => of([] as Dsp[]))), {
    initialValue: [] as Dsp[],
  });

  protected readonly availableDsps = computed(() => {
    const used = new Set(this.track()?.distributions.map((d) => d.dspId) ?? []);
    return this.dsps().filter((d) => !used.has(d.id));
  });

  protected readonly transitions = computed(() => {
    const t = this.track();
    return t ? ALLOWED_TRANSITIONS[t.status] : [];
  });

  constructor() {
    toObservable(this.id)
      .pipe(
        switchMap((id) => {
          this.track.set(null);
          this.loadError.set('');
          const numericId = Number(id);
          if (!Number.isInteger(numericId) || numericId <= 0) throw new Error('Invalid track id.');
          return this.api.getTrack(numericId);
        }),
      )
      .subscribe({
        next: (t) => this.track.set(t),
        error: (err) => this.loadError.set(err instanceof Error && !('status' in err) ? err.message : describeError(err)),
      });
  }

  toggle(dspId: number): void {
    const next = new Set(this.selected());
    if (next.has(dspId)) next.delete(dspId);
    else next.add(dspId);
    this.selected.set(next);
  }

  distribute(): void {
    const t = this.track();
    if (!t) return;
    this.run(this.api.distribute(t.id, [...this.selected()]), () => this.selected.set(new Set()));
  }

  changeStatus(status: TrackStatus): void {
    const t = this.track();
    if (t) this.run(this.api.updateStatus(t.id, status));
  }

  private run(request: ReturnType<ApiService['getTrack']>, onSuccess?: () => void): void {
    this.busy.set(true);
    this.actionError.set('');
    request.subscribe({
      next: (updated) => {
        this.track.set(updated);
        onSuccess?.();
        this.busy.set(false);
      },
      error: (err) => {
        this.actionError.set(describeError(err));
        this.busy.set(false);
      },
    });
  }
}
