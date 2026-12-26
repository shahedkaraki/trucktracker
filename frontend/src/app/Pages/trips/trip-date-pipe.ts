import { Pipe, PipeTransform } from '@angular/core';

@Pipe({ name: 'tripDate' })
export class TripDatePipe implements PipeTransform {
  transform(value: string | null | undefined): string {
    if (!value) return '—';
    const date = new Date(value);
    const time = date.toLocaleTimeString('en-GB', { hour: '2-digit', minute: '2-digit' });
    const day = 24 * 60 * 60 * 1000;
    const same = (t: number) => new Date(t).toDateString() === date.toDateString();
    if (same(Date.now())) return `Today, ${time}`;
    if (same(Date.now() + day)) return `Tomorrow, ${time}`;
    if (same(Date.now() - day)) return `Yesterday, ${time}`;
    return `${date.toLocaleDateString('en-GB', { day: '2-digit', month: 'short' })}, ${time}`;
  }
}
