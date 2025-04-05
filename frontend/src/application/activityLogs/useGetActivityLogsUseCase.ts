import { useQuery } from '@tanstack/react-query';
import { activityLogApi } from '@/infrastructure/http/ActivityLogApiAdapter';

export function useGetActivityLogsUseCase(page: number, pageSize: number) {
  return useQuery({
    queryKey: ['activity-logs', page, pageSize],
    queryFn: () => activityLogApi.getAll(page, pageSize),
    placeholderData: (prev) => prev,
  });
}
