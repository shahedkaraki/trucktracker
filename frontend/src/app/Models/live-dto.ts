import { AlertType } from './common-dto';

export interface LivePing {
  tripId: number;
  reference: string;
  truckId: number | null;
  truckPlate: string | null;
  latitude: number;
  longitude: number;
  speedKmh: number;
  recordedAt: string;
}

export interface LiveAlert {
  id: number;
  tripId: number;
  type: AlertType;
  message: string;
  latitude: number;
  longitude: number;
  createdAt: string;
}

export interface LiveNotification {
  title: string;
  message: string;
  link: string | null;
}

export interface LiveTruck {
  tripId: number;
  reference: string;
  truckId: number | null;
  truckPlate: string | null;
  driverId: number | null;
  driverName: string | null;
  latitude: number | null;
  longitude: number | null;
  speedKmh: number | null;
  lastUpdate: string | null;
  hasOpenAlert: boolean;
  expectedArrival: string;
}

export interface PublicTracking {
  reference: string;
  status: string;
  expectedArrival: string;
  lastPosition: { latitude: number; longitude: number; recordedAt: string } | null;
  stops: { sequence: number; zoneName: string; latitude: number; longitude: number; arrivedAt: string | null }[];
}
