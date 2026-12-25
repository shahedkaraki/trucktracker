import { Component, inject, input, output, signal } from '@angular/core';
import { apiErrors } from '../../../Core/api';
import { AlertService } from '../../../Core/Services/alert-service';
import { ToastService } from '../../../Core/Services/toast-service';
import { Modal } from '../modal/modal';

@Component({
  selector: 'rs-resolve-dialog',
  imports: [Modal],
  templateUrl: './resolve-dialog.html',
  styleUrl: './resolve-dialog.css',
})
export class ResolveDialog {
  private alerts = inject(AlertService);
  private toast = inject(ToastService);

  readonly alertId = input.required<number>();
  readonly message = input('');
  readonly done = output<void>();
  readonly closed = output<void>();
  readonly error = signal('');
  readonly quick = ['Called driver, slowed down.', 'Wrong turn, driver rerouted.', 'GPS drift, no action needed.'];

  save(note: string): void {
    if (!note.trim()) {
      this.error.set('A resolution note is required.');
      return;
    }
    this.alerts.resolve(this.alertId(), note.trim()).subscribe({
      next: () => {
        this.toast.show('Alert resolved');
        this.done.emit();
      },
      error: (e) => this.error.set(apiErrors(e)[0]),
    });
  }
}
