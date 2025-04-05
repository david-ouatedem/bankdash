import type { UserRole } from '../enums/UserRole';

export interface User {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  role: UserRole;
  isActive: boolean;
  createdAt: string;
}

export interface AuthUser {
  accessToken: string;
  email: string;
  firstName: string;
  lastName: string;
  role: UserRole;
}
