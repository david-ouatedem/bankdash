import { useQuery } from '@tanstack/react-query';
import { transactionRepository } from '@/infrastructure/http/TransactionApiAdapter';
import type { TransactionFilters } from '@/domain/ports/ITransactionRepository';

export function useGetTransactionsUseCase(filters: TransactionFilters) {
  return useQuery({
    queryKey: ['transactions', filters],
    queryFn: () => transactionRepository.getFiltered(filters),
    placeholderData: (prev) => prev,
  });
}
