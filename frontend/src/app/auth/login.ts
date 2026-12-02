import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { describeError } from '../core/api.service';
import { AuthService } from '../core/auth.service';

@Component({
  selector: 'app-login',
  imports: [FormsModule],
  template: `
    @if (auth.isLoggedIn()) {
      <span class="signed-in">Signed in</span>
      <button type="button" (click)="auth.logout()">Sign out</button>
    } @else {
      <form (ngSubmit)="submit()" class="login">
        <input name="username" [(ngModel)]="username" placeholder="Username" autocomplete="username" required />
        <input
          name="password"
          type="password"
          [(ngModel)]="password"
          placeholder="Password"
          autocomplete="current-password"
          required
        />
        <button type="submit" [disabled]="busy()">Sign in</button>
      </form>
      @if (error()) {
        <span class="error">{{ error() }}</span>
      }
    }
  `,
  styles: `
    :host { display: flex; gap: 0.5rem; align-items: center; flex-wrap: wrap; }
    .login { display: flex; gap: 0.5rem; }
    input { width: 9rem; }
    .signed-in { color: #d1d5db; }
    .error { color: #fca5a5; }
  `,
})
export class Login {
  protected readonly auth = inject(AuthService);
  protected username = '';
  protected password = '';
  protected readonly busy = signal(false);
  protected readonly error = signal('');

  submit(): void {
    this.busy.set(true);
    this.error.set('');
    this.auth.login(this.username, this.password).subscribe({
      next: () => {
        this.password = '';
        this.busy.set(false);
      },
      error: (err) => {
        this.error.set(err.status === 401 ? 'Invalid username or password.' : describeError(err));
        this.busy.set(false);
      },
    });
  }
}
