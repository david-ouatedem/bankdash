import { useMutation } from '@tanstack/react-query';
import { transactionRepository } from '@/infrastructure/http/TransactionApiAdapter';

export function useExportCsvUseCase() {
  return useMutation({
    mutationFn: ({ accountId, from, to }: { accountId?: string; from?: string; to?: string }) =>
      transactionRepository.exportCsv(accountId, from, to),
    onSuccess: (blob) => {
      const url = URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = `transactions_${new Date().toISOString().split('T')[0]}.csv`;
      a.click();
      URL.revokeObjectURL(url);
    },
  });
}
