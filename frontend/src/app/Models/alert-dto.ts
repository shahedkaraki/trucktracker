import { AlertStatus, AlertType } from './common-dto';

export interface Alert {
  id: number;
  tripId: number;
  tripReference: string;
  type: AlertType;
  status: AlertStatus;
  message: string;
  latitude: number;
  longitude: number;
  createdAt: string;
  handledBy: string | null;
  handledAt: string | null;
  resolutionNote: string | null;
}
