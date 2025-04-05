import { useMutation, useQueryClient } from '@tanstack/react-query';
import { userApi } from '@/infrastructure/http/UserApiAdapter';

export function useCreateUserUseCase() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: userApi.create,
    onSuccess: () => qc.invalidateQueries({ queryKey: ['users'] }),
  });
}
