import { AlertStatus, AlertType, TripStatus, ZoneType } from './common-dto';

export interface TripListItem {
  id: number;
  reference: string;
  customerName: string;
  truckPlate: string | null;
  driverName: string | null;
  plannedStart: string;
  expectedArrival: string;
  status: TripStatus;
}

export interface CreateTripRequest {
  customerId: number;
  reference: string;
  plannedStart: string;
  expectedArrival: string;
  stops: { zoneId: number; sequence: number }[];
  customerName?: string;
  customerPhone?: string;
  customerEmail?: string;
}

export interface TripStop {
  stopId: number;
  zoneId: number;
  zoneName: string;
  zoneType: ZoneType;
  sequence: number;
  arrivedAt: string | null;
  receiverName: string | null;
  podPhotoUrl: string | null;
}

export interface Trip {
  id: number;
  reference: string;
  customerId: number;
  customerName: string;
  customerPhone: string;
  customerEmail: string;
  truckId: number | null;
  driverId: number | null;
  plannedStart: string;
  expectedArrival: string;
  status: TripStatus;
  trackingToken: string;
  stops: TripStop[];
  cancelReason: string | null;
}

export interface RoutePoint {
  latitude: number;
  longitude: number;
  speedKmh: number;
  recordedAt: string;
}

export interface TripDetails {
  trip: Trip;
  truckPlate: string | null;
  driverName: string | null;
  startedAt: string | null;
  deliveredAt: string | null;
  alerts: { id: number; type: AlertType; status: AlertStatus; message: string; createdAt: string }[];
  route: RoutePoint[];
}

export interface TripReplay {
  tripId: number;
  reference: string;
  startedAt: string | null;
  deliveredAt: string | null;
  points: RoutePoint[];
  alerts: { type: AlertType; message: string; latitude: number; longitude: number; createdAt: string }[];
}

export interface MyTripStop {
  stopId: number;
  sequence: number;
  zoneName: string;
  zoneType: ZoneType;
  latitude: number;
  longitude: number;
  arrivedAt: string | null;
  hasProofOfDelivery: boolean;
}

export interface MyTrip {
  id: number;
  reference: string;
  customerName: string;
  customerPhone: string;
  status: TripStatus;
  plannedStart: string;
  expectedArrival: string;
  truckPlate: string | null;
  stops: MyTripStop[];
}
