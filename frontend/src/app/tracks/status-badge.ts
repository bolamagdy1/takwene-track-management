import { Component, input } from '@angular/core';

@Component({
  selector: 'app-status-badge',
  template: `<span class="badge" [class]="'badge ' + status()">{{ status() }}</span>`,
  styles: `
    .badge {
      display: inline-block;
      padding: 0.1rem 0.55rem;
      border-radius: 999px;
      font-size: 0.8rem;
      font-weight: 600;
      text-transform: capitalize;
      border: 1px solid currentColor;
    }
    .draft { color: #6b7280; }
    .submitted, .pending { color: #b45309; }
    .distributed, .live { color: #047857; }
    .rejected { color: #b91c1c; }
  `,
})
export class StatusBadge {
  readonly status = input.required<string>();
}
