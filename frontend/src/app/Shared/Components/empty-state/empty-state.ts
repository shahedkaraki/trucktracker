import { Component, input } from '@angular/core';
import { Icon } from '../icon/icon';

@Component({
  selector: 'rs-empty',
  imports: [Icon],
  template: `<div class="rs-empty"><div class="rs-ic"><rs-icon [name]="icon()" /></div><b>{{ title() }}</b><ng-content /></div>`,
})
export class EmptyState {
  readonly icon = input('inbox');
  readonly title = input.required<string>();
}
