import type { TransactionType } from '../enums/TransactionType';

export interface Transaction {
  id: string;
  accountId: string;
  amount: number;
  currency: string;
  type: TransactionType;
  description: string;
  balanceAfter: number;
  executedAt: string;
}
