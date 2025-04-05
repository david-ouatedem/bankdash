export const ROUTES = {
  LOGIN: '/login',
  DASHBOARD: '/dashboard',
  CLIENTS: '/dashboard/clients',
  CLIENT_DETAIL: (id: string) => `/dashboard/clients/${id}`,
  TRANSACTIONS: '/transactions',
  ADMIN_USERS: '/admin/users',
  ADMIN_LOGS: '/admin/logs',
} as const;
