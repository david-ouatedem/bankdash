import { useMutation, useQueryClient } from '@tanstack/react-query';
import { userApi } from '@/infrastructure/http/UserApiAdapter';

export function useDisableUserUseCase() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => userApi.disable(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['users'] }),
  });
}

export function useAssignRoleUseCase() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: ({ id, role }: { id: string; role: string }) => userApi.assignRole(id, role),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['users'] }),
  });
}
