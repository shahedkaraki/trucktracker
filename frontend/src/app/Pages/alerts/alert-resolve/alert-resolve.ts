import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, input, output, signal } from '@angular/core';
import { finalize } from 'rxjs';
import { apiErrors } from '../../../Core/api';
import { AlertService } from '../../../Core/Services/alert-service';
import { ToastService } from '../../../Core/Services/toast-service';
import { Alert } from '../../../Models/alert-dto';
import { Icon } from '../../../Shared/Components/icon/icon';
import { Modal } from '../../../Shared/Components/modal/modal';
import { STATUS } from '../../../Shared/Components/status-badge/status-badge';
import { fmtDT } from '../../../Shared/rs-view';

@Component({
    selector: 'app-alert-resolve',
    imports: [Modal, Icon],
    templateUrl: './alert-resolve.html',
    styleUrl: './alert-resolve.css',
})
export class AlertResolve {
    private alerts = inject(AlertService);
    private toast = inject(ToastService);

    readonly alert = input.required<Alert>();
    readonly plate = input<string | null | undefined>('');
    readonly done = output<void>();
    readonly closed = output<void>();
    readonly error = signal('');
    readonly saving = signal(false);
    readonly types = STATUS;
    readonly fmtDT = fmtDT;
    readonly quick = ['Called driver, slowed down.', 'Wrong turn, driver rerouted.', 'GPS drift, no action needed.'];

    subtitle(): string {
        const a = this.alert();
        return [this.types[a.type]?.label ?? a.type, this.plate(), a.tripReference].filter(Boolean).join(' · ');
    }

    save(note: string): void {
        if (this.saving()) return;
        if (!note.trim()) {
            this.error.set('A resolution note is required.');
            return;
        }
        this.error.set('');
        this.saving.set(true);
        this.alerts.resolve(this.alert().id, note.trim()).pipe(
            finalize(() => this.saving.set(false))
        ).subscribe({
            next: () => {
                this.toast.show('Alert resolved');
                this.done.emit();
            },
            error: (e: HttpErrorResponse) => this.error.set(apiErrors(e)[0]),
        });
    }
}