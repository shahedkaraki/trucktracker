import { TruckStatus, ZoneType } from './common-dto';

export interface Customer {
  id: number;
  name: string;
  phone: string;
  email: string;
  isActive: boolean;
}

export interface Truck {
  id: number;
  plateNumber: string;
  model: string;
  capacityTons: number;
  status: TruckStatus;
  photoUrl: string | null;
}

export interface Zone {
  id: number;
  customerId: number | null;
  customerName: string | null;
  name: string;
  type: ZoneType;
  latitude: number;
  longitude: number;
  radiusMeters: number;
}

export interface DriverOption {
  id: number;
  fullName: string;
}
