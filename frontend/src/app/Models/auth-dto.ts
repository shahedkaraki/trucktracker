import { Role } from './common-dto';

export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  expiresAt: string;
  userId: number;
  fullName: string;
  role: Role;
  mustChangePassword: boolean;
}
