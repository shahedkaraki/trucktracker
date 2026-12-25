import { Role } from './common-dto';

export interface User {
  id: number;
  fullName: string;
  email: string;
  phoneNumber: string;
  role: Role;
  isActive: boolean;
  mustChangePassword: boolean;
  photoUrl: string | null;
  licenceNumber: string | null;
  licenceExpiry: string | null;
}

export interface CreateUser {
  fullName: string;
  email: string;
  phoneNumber: string;
  role: Role;
  temporaryPassword: string;
  licenceNumber: string | null;
  licenceExpiry: string | null;
}

export interface UpdateProfile {
  fullName: string;
  phoneNumber: string;
  licenceNumber: string | null;
  licenceExpiry: string | null;
}

export interface AppNotification {
  id: number;
  title: string;
  message: string;
  link: string | null;
  isRead: boolean;
  createdAt: string;
}

export interface AuditLog {
  id: number;
  userId: number | null;
  userName: string | null;
  action: string;
  entityName: string;
  entityId: string;
  details: string | null;
  timestamp: string;
}
