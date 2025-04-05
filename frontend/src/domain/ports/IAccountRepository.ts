import type { Account } from '../entities/Account';
import type { Transaction } from '../entities/Transaction';

export interface PagedResult<T> {
  data: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

export interface AccountDetail {
  account: Account;
  recentTransactions: Transaction[];
}

export interface IAccountRepository {
  getAll(page: number, pageSize: number, search?: string): Promise<PagedResult<Account>>;
  getById(id: string): Promise<AccountDetail>;
}
