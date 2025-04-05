import type { AuthUser } from '../entities/User';

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
  role: string;
}

export interface IAuthRepository {
  login(req: LoginRequest): Promise<AuthUser>;
  refresh(): Promise<AuthUser>;
  logout(): Promise<void>;
}
