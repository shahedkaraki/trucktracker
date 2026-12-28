import * as L from 'leaflet';

const TRUCK_SVG =
    '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M14 18V6a2 2 0 0 0-2-2H4a2 2 0 0 0-2 2v11a1 1 0 0 0 1 1h2"/><path d="M15 18H9"/><path d="M19 18h2a1 1 0 0 0 1-1v-3.65a1 1 0 0 0-.22-.624l-3.48-4.35A1 1 0 0 0 17.52 8H14"/><circle cx="17" cy="18" r="2"/><circle cx="7" cy="18" r="2"/></svg>';

type When = string | number | Date | null | undefined;

// names go into Leaflet popups and tooltips as HTML, so they are escaped first
export const esc = (s: string | null | undefined): string =>
    String(s ?? '').replace(/[&"'<>]/g, (c) => `&#${c.charCodeAt(0)};`);

export const fmtT = (t: When): string =>
    t ? new Date(t).toLocaleTimeString('en-GB', { hour: '2-digit', minute: '2-digit' }) : '';

export const fmtD = (t: When): string =>
    t ? new Date(t).toLocaleDateString('en-GB', { day: '2-digit', month: 'short', year: 'numeric' }) : '-';

export function fmtDT(t: When): string {
    if (!t) return '-';
    const date = new Date(t);
    const day = (offset: number) => new Date(Date.now() + offset * 86_400_000).toDateString() === date.toDateString();
    const time = fmtT(date);
    if (day(0)) return `Today, ${time}`;
    if (day(1)) return `Tomorrow, ${time}`;
    if (day(-1)) return `Yesterday, ${time}`;
    return `${date.toLocaleDateString('en-GB', { day: '2-digit', month: 'short' })}, ${time}`;
}

export const truckMarker = (plate: string | null, alert: boolean): L.DivIcon =>
    L.divIcon({
        className: '',
        iconSize: [40, 40],
        iconAnchor: [20, 20],
        popupAnchor: [0, -18],
        html: `<div class="rs-tk ${alert ? 'rs-alert' : ''}"><span class="rs-tk-pulse"></span><div class="rs-tk-body">${TRUCK_SVG}</div>${plate ? `<div class="rs-tk-label">${esc(plate)}</div>` : ''}</div>`,
    });