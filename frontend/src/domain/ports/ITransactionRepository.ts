import type { Transaction } from '../entities/Transaction';
import type { TransactionType } from '../enums/TransactionType';
import type { PagedResult } from './IAccountRepository';

export interface TransactionFilters {
  accountId?: string;
  from?: string;
  to?: string;
  minAmount?: number;
  maxAmount?: number;
  type?: TransactionType;
  page?: number;
  pageSize?: number;
}

export interface ITransactionRepository {
  getFiltered(filters: TransactionFilters): Promise<PagedResult<Transaction>>;
  exportCsv(accountId?: string, from?: string, to?: string): Promise<Blob>;
}
