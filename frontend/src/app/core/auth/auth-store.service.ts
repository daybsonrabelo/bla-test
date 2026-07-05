import { computed, Injectable, signal } from '@angular/core';
import { AuthSession } from './auth.models';

const storageKey = 'bla-task-manager-session';

@Injectable({ providedIn: 'root' })
export class AuthStoreService {
  private readonly sessionState = signal<AuthSession | null>(this.readSession());

  readonly session = computed(() => this.sessionState());
  readonly token = computed(() => this.sessionState()?.token ?? '');
  readonly isAuthenticated = computed(() => Boolean(this.sessionState()?.token));

  setSession(session: AuthSession): void {
    this.sessionState.set(session);
    localStorage.setItem(storageKey, JSON.stringify(session));
  }

  clearSession(): void {
    this.sessionState.set(null);
    localStorage.removeItem(storageKey);
  }

  private readSession(): AuthSession | null {
    const rawValue = localStorage.getItem(storageKey);

    if (!rawValue) {
      return null;
    }

    try {
      return JSON.parse(rawValue) as AuthSession;
    } catch {
      localStorage.removeItem(storageKey);
      return null;
    }
  }
}