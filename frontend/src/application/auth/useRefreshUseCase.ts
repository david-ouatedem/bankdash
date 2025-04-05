import { useQuery } from '@tanstack/react-query';
import { authRepository } from '@/infrastructure/http/AuthApiAdapter';

export function useRefreshUseCase() {
  return useQuery({
    queryKey: ['auth', 'refresh'],
    queryFn: () => authRepository.refresh(),
    retry: false,
    staleTime: Infinity,
  });
}
