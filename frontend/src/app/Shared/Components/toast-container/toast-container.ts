import { Component, inject } from '@angular/core';
import { ToastService } from '../../../Core/Services/toast-service';
import { Icon } from '../icon/icon';

@Component({
  selector: 'rs-toasts',
  imports: [Icon],
  templateUrl: './toast-container.html',
  styleUrl: './toast-container.css',
})
export class ToastContainer {
  readonly toast = inject(ToastService);
}
