import type { AccountStatus } from '../enums/AccountStatus';

export interface Account {
  id: string;
  accountNumber: string;
  clientName: string;
  clientEmail: string;
  balance: number;
  currency: string;
  status: AccountStatus;
  openedAt: string;
}
