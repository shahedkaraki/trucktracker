import { Component, computed, input } from '@angular/core';
import { mediaUrl } from '../../../Core/api';

@Component({
  selector: 'rs-avatar',
  template: `
    @if (photoUrl()) {
      <span class="rs-avatar {{ size() }}" [style.background-image]="photo()"></span>
    } @else {
      <span class="rs-avatar {{ size() }}" [style.background]="color()">{{ initials() }}</span>
    }
  `,
  styles: ':host { display: contents; }',
})
export class Avatar {
  readonly name = input('');
  readonly photoUrl = input<string | null>(null);
  readonly size = input('');

  readonly photo = computed(() => `url('${mediaUrl(this.photoUrl())}')`);
  readonly initials = computed(() => this.name().split(/[\s-]+/).filter(Boolean).map((w) =>
    w[0]).slice(0, 2).join(''));

  // The same name always gets the same colour.
  readonly color = computed(() => {
    let hue = 0;
    for (const c of this.name()) hue = (hue * 31 + c.charCodeAt(0)) % 360;
    return `hsl(${hue} 32% 38%)`;
  });
}