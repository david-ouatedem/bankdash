import type { ITransactionRepository, TransactionFilters } from '@/domain/ports/ITransactionRepository';
import type { PagedResult } from '@/domain/ports/IAccountRepository';
import type { Transaction } from '@/domain/entities/Transaction';
import { apiClient } from './axiosClient';

export class TransactionApiAdapter implements ITransactionRepository {
  async getFiltered(filters: TransactionFilters): Promise<PagedResult<Transaction>> {
    const { data } = await apiClient.get('/transactions', { params: filters });
    return data;
  }

  async exportCsv(accountId?: string, from?: string, to?: string): Promise<Blob> {
    const { data } = await apiClient.get('/transactions/export', {
      params: { accountId, from, to },
      responseType: 'blob',
    });
    return data;
  }
}

export const transactionRepository: ITransactionRepository = new TransactionApiAdapter();
