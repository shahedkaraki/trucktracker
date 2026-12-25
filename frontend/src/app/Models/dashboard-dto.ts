import { AlertType } from './common-dto';

export interface Kpis {
  trucksOnTheRoad: number;
  tripsToday: number;
  onTimeRatePercent: number;
  openAlerts: number;
}

export interface DailyCount {
  day: string;
  count: number;
}

export interface AlertTypeCount {
  type: AlertType;
  count: number;
}

export interface DriverDashboard {
  tripsThisMonth: number;
  onTimeRatePercent: number;
  alerts: number;
}
