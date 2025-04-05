import type { User } from '@/domain/entities/User';
import type { PagedResult } from '@/domain/ports/IAccountRepository';
import { apiClient } from './axiosClient';

export const userApi = {
  getAll: async (page: number, pageSize: number): Promise<PagedResult<User>> => {
    const { data } = await apiClient.get('/users', { params: { page, pageSize } });
    return data;
  },
  create: async (payload: { email: string; password: string; firstName: string; lastName: string; role: string }): Promise<User> => {
    const { data } = await apiClient.post('/users', payload);
    return data;
  },
  disable: async (id: string): Promise<void> => {
    await apiClient.patch(`/users/${id}/disable`);
  },
  assignRole: async (id: string, role: string): Promise<void> => {
    await apiClient.patch(`/users/${id}/role`, { role });
  },
};
