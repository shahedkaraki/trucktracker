export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

export type Role = 'Admin' | 'Dispatcher' | 'Driver';
export type TripStatus = 'Planned' | 'Dispatched' | 'InTransit' | 'Delivered' | 'Completed' | 'Cancelled';
export type TruckStatus = 'Available' | 'OnTrip' | 'Maintenance';
export type ZoneType = 'Delivery' | 'Warehouse' | 'Restricted';
export type AlertType = 'Speeding' | 'RestrictedZone';
export type AlertStatus = 'Open' | 'Acknowledged' | 'Resolved';
