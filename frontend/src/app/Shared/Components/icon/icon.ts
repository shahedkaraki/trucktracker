import { Component, ElementRef, effect, inject, input } from '@angular/core';
import { createElement, icons } from 'lucide';

@Component({
  selector: 'rs-icon',
  template: '',
  styles: ':host { display: contents; }',
})
export class Icon {
  readonly name = input.required<string>();
  private host = inject<ElementRef<HTMLElement>>(ElementRef);

  constructor() {
    effect(() => {
      const key = this.name()
        .split('-')
        .map((part) => part[0].toUpperCase() + part.slice(1))
        .join('') as keyof typeof icons;
      const node = icons[key];
      const svg = node ? createElement(node) : null;
      svg?.classList.add('lucide'); // the template's CSS sizes icons by this class
      this.host.nativeElement.replaceChildren(...(svg ? [svg] : []));
    });
  }
}
