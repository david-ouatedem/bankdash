import { useMutation } from '@tanstack/react-query';
import { authRepository } from '@/infrastructure/http/AuthApiAdapter';
import type { LoginRequest } from '@/domain/ports/IAuthRepository';

export function useLoginUseCase() {
  return useMutation({
    mutationFn: (req: LoginRequest) => authRepository.login(req),
  });
}
