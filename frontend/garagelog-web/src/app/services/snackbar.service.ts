import { Injectable, signal } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class SnackbarService {
  readonly message = signal('');
  readonly visible = signal(false);

  private timeoutId: ReturnType<typeof setTimeout> | undefined;
  type: any;

  show(message: string, type: string): void {
    if (this.timeoutId) {
      clearTimeout(this.timeoutId);
    }
    this.type = type
    this.message.set(message);
    this.visible.set(true);
    this.timeoutId = setTimeout(() => this.dismiss(), 5000);
  }

  dismiss(): void {
    if (this.timeoutId) {
      clearTimeout(this.timeoutId);
      this.timeoutId = undefined;
    }

    this.visible.set(false);
    this.message.set('');
  }
}
