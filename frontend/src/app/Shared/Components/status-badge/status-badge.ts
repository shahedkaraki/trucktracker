import { Component, computed, input } from '@angular/core';
import { Icon } from '../icon/icon';

export const STATUS: Record<string, { label: string; icon: string }> = {
  Planned: { label: 'Planned', icon: 'calendar-clock' },
  Dispatched: { label: 'Dispatched', icon: 'send' },
  InTransit: { label: 'In transit', icon: 'truck' },
  Delivered: { label: 'Delivered', icon: 'package-check' },
  Completed: { label: 'Completed', icon: 'circle-check' },
  Cancelled: { label: 'Cancelled', icon: 'circle-x' },
  Available: { label: 'Available', icon: 'circle-check' },
  OnTrip: { label: 'On trip', icon: 'truck' },
  Maintenance: { label: 'Maintenance', icon: 'wrench' },
  Open: { label: 'Open', icon: 'circle-alert' },
  Acknowledged: { label: 'Acknowledged', icon: 'eye' },
  Resolved: { label: 'Resolved', icon: 'check' },
  Speeding: { label: 'Speeding', icon: 'gauge' },
  RestrictedZone: { label: 'Restricted zone', icon: 'shield-alert' },
  Delivery: { label: 'Delivery', icon: 'map-pin' },
  Warehouse: { label: 'Warehouse', icon: 'warehouse' },
  Restricted: { label: 'Restricted', icon: 'ban' },
};

@Component({
  selector: 'rs-status',
  imports: [Icon],
  template: `<span class="rs-status status-{{ value().toLowerCase() }}"><rs-icon [name]="info().icon" />{{ info().label }}</span>`,
})
export class StatusBadge {
  readonly value = input.required<string>();
  readonly info = computed(() => STATUS[this.value()] ?? { label: this.value(), icon: 'circle' });
}
