import type { ActivityLog } from '@/domain/entities/ActivityLog';
import type { PagedResult } from '@/domain/ports/IAccountRepository';
import { apiClient } from './axiosClient';

export const activityLogApi = {
  getAll: async (page: number, pageSize: number): Promise<PagedResult<ActivityLog>> => {
    const { data } = await apiClient.get('/activity-logs', { params: { page, pageSize } });
    return data;
  },
};
