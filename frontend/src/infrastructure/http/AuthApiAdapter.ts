import type { AuthUser } from '@/domain/entities/User';
import type { IAuthRepository, LoginRequest } from '@/domain/ports/IAuthRepository';
import { AccessTokenStore } from '@/application/services/AccessTokenStore';
import { apiClient } from './axiosClient';

export class AuthApiAdapter implements IAuthRepository {
  async login(req: LoginRequest): Promise<AuthUser> {
    const { data } = await apiClient.post('/auth/login', req);
    AccessTokenStore.set(data.accessToken);
    return data as AuthUser;
  }

  async refresh(): Promise<AuthUser> {
    const { data } = await apiClient.post('/auth/refresh');
    AccessTokenStore.set(data.accessToken);
    return data as AuthUser;
  }

  async logout(): Promise<void> {
    await apiClient.post('/auth/logout');
    AccessTokenStore.clear();
  }
}

export const authRepository: IAuthRepository = new AuthApiAdapter();
