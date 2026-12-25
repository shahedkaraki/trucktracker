import { Component, computed, input, output } from '@angular/core';
import { PagedResult } from '../../../Models/common-dto';

@Component({
  selector: 'rs-pager',
  templateUrl: './pager.html',
  styleUrl: './pager.css',
})
export class Pager {
  readonly result = input.required<PagedResult<unknown>>();
  readonly pageChange = output<number>();
  readonly pages = computed(() => Array.from({ length: this.result().totalPages }, (_, i) => i + 1));
  readonly from = computed(() => (this.result().page - 1) * this.result().pageSize + 1);
  readonly to = computed(() => this.from() + this.result().items.length - 1);
}
