import * as L from 'leaflet';
import { ZoneType } from '../Models/common-dto';

export const AMMAN: L.LatLngTuple = [31.95, 35.91];
export const ZONE_COLOR: Record<ZoneType, string> = {
  Delivery: '#2F74C6',
  Warehouse: '#7357D1',
  Restricted: '#D2402F',
};

export function createMap(element: HTMLElement, zoom = 11): L.Map {
  const map = L.map(element).setView(AMMAN, zoom);
  L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', { attribution: '© OpenStreetMap' }).addTo(map);
  setTimeout(() => map.invalidateSize(), 100);
  return map;
}

export function zoneCircle(zone: { latitude: number; longitude: number; radiusMeters: number; type: ZoneType; name: string }): L.Circle {
  const color = ZONE_COLOR[zone.type];
  return L.circle([zone.latitude, zone.longitude], {
    radius: zone.radiusMeters,
    color,
    fillColor: color,
    fillOpacity: 0.12,
    dashArray: zone.type === 'Restricted' ? '6 5' : undefined,
  }).bindTooltip(zone.name);
}

export const stopIcon = (label: number, done: boolean): L.DivIcon =>
  L.divIcon({
    className: '',
    iconSize: [28, 28],
    iconAnchor: [14, 14],
    html: `<div class="rs-stop-mk status-delivery ${done ? 'rs-done' : ''}">${label}</div>`,
  });

export const truckIcon = (plate: string, alert: boolean): L.DivIcon =>
  L.divIcon({
    className: '',
    iconSize: [40, 40],
    iconAnchor: [20, 20],
    html: `<div class="rs-tk ${alert ? 'rs-alert' : ''}"><span class="rs-tk-pulse"></span><div class="rs-tk-body">🚚</div><div class="rs-tk-label">${plate.replace(/[<>&]/g, '')}</div></div>`,
  });
