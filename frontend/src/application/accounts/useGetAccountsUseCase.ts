import { useQuery } from '@tanstack/react-query';
import { accountRepository } from '@/infrastructure/http/AccountApiAdapter';

export function useGetAccountsUseCase(page: number, pageSize: number, search?: string) {
  return useQuery({
    queryKey: ['accounts', page, pageSize, search],
    queryFn: () => accountRepository.getAll(page, pageSize, search),
    placeholderData: (prev) => prev,
  });
}
