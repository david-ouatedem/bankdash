import { useQuery } from '@tanstack/react-query';
import { accountRepository } from '@/infrastructure/http/AccountApiAdapter';

export function useGetAccountByIdUseCase(id: string) {
  return useQuery({
    queryKey: ['accounts', id],
    queryFn: () => accountRepository.getById(id),
    enabled: !!id,
  });
}
