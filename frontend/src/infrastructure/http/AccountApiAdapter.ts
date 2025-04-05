import type { IAccountRepository, PagedResult, AccountDetail } from '@/domain/ports/IAccountRepository';
import type { Account } from '@/domain/entities/Account';
import { apiClient } from './axiosClient';

export class AccountApiAdapter implements IAccountRepository {
  async getAll(page: number, pageSize: number, search?: string): Promise<PagedResult<Account>> {
    const { data } = await apiClient.get('/accounts', { params: { page, pageSize, search } });
    return data;
  }

  async getById(id: string): Promise<AccountDetail> {
    const { data } = await apiClient.get(`/accounts/${id}`);
    return data;
  }
}

export const accountRepository: IAccountRepository = new AccountApiAdapter();
