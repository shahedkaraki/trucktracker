import { Injectable, signal } from '@angular/core';

export interface Toast {
  id: number;
  title: string;
  message: string;
  kind: 'ok' | 'warn' | 'err';
}

@Injectable({
  providedIn: 'root'
})
export class ToastService {
  readonly toasts = signal<Toast[]>([]);
  private nextId = 0;

  show(title: string, message = '', kind: Toast['kind'] = 'ok'): void {
    const id = ++this.nextId;
    this.toasts.update((list) => [...list, { id, title, message, kind }]);
    setTimeout(() => this.toasts.update((list) => list.filter((t) => t.id !== id)), 4200);
  }
}
