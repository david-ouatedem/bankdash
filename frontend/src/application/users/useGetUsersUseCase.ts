import { useQuery } from '@tanstack/react-query';
import { userApi } from '@/infrastructure/http/UserApiAdapter';

export function useGetUsersUseCase(page: number, pageSize: number) {
  return useQuery({
    queryKey: ['users', page, pageSize],
    queryFn: () => userApi.getAll(page, pageSize),
    placeholderData: (prev) => prev,
  });
}
