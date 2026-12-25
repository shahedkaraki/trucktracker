import { Component, input, output } from '@angular/core';
import { Icon } from '../icon/icon';

@Component({
  selector: 'rs-modal',
  imports: [Icon],
  templateUrl: './modal.html',
  styleUrl: './modal.css',
})
export class Modal {
  readonly title = input.required<string>();
  readonly subtitle = input('');
  readonly drawer = input(false);
  readonly closed = output<void>();
}
