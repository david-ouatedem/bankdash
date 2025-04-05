import { useEffect, useState } from 'react';
import {
  createBrowserRouter,
  RouterProvider,
  Navigate,
} from 'react-router-dom';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { Toaster } from '@/presentation/components/ui/sonner';
import { AuthLayout } from '@/presentation/layouts/AuthLayout';
import { AppLayout } from '@/presentation/layouts/AppLayout';
import { ProtectedRoute } from '@/presentation/router/ProtectedRoute';
import { LoginPage } from '@/presentation/pages/auth/LoginPage';
import { RegisterPage } from '@/presentation/pages/auth/RegisterPage';
import { DashboardPage } from '@/presentation/pages/dashboard/DashboardPage';
import { ClientListPage } from '@/presentation/pages/clients/ClientListPage';
import { ClientDetailPage } from '@/presentation/pages/clients/ClientDetailPage';
import { TransactionsPage } from '@/presentation/pages/transactions/TransactionsPage';
import { UsersPage } from '@/presentation/pages/admin/UsersPage';
import { ActivityLogsPage } from '@/presentation/pages/admin/ActivityLogsPage';
import { AccessTokenStore } from '@/application/services/AccessTokenStore';
import { AuthService } from '@/application/services/AuthService';
import { authRepository } from '@/infrastructure/http/AuthApiAdapter';
import { ROUTES } from '@/presentation/router/routes';
import type { UserRole } from '@/domain/enums/UserRole';

const queryClient = new QueryClient({
  defaultOptions: {
    queries: { retry: 1, refetchOnWindowFocus: false },
  },
});

function buildRouter(role: UserRole | null) {
  return createBrowserRouter([
    {
      path: '/',
      element: <Navigate to={ROUTES.DASHBOARD} replace />,
    },
    {
      element: <AuthLayout />,
      children: [
        { path: ROUTES.LOGIN, element: <LoginPage /> },
        { path: '/register', element: <RegisterPage /> },
      ],
    },
    {
      element: <ProtectedRoute />,
      children: [
        {
          element: <AppLayout />,
          children: [
            { path: ROUTES.DASHBOARD, element: <DashboardPage /> },
            { path: ROUTES.CLIENTS, element: <ClientListPage /> },
            { path: '/dashboard/clients/:id', element: <ClientDetailPage /> },
            { path: ROUTES.TRANSACTIONS, element: <TransactionsPage /> },
            {
              element: <ProtectedRoute allowedRoles={['Admin']} currentRole={role} />,
              children: [
                { path: ROUTES.ADMIN_USERS, element: <UsersPage /> },
                { path: ROUTES.ADMIN_LOGS, element: <ActivityLogsPage /> },
              ],
            },
          ],
        },
      ],
    },
    { path: '*', element: <Navigate to={ROUTES.DASHBOARD} replace /> },
  ]);
}

export function App() {
  const [ready, setReady] = useState(false);
  const [role, setRole] = useState<UserRole | null>(null);

  useEffect(() => {
    authRepository
      .refresh()
      .then(() => {
        const token = AccessTokenStore.get();
        if (token) {
          setRole(AuthService.decodeToken(token).role);
        }
      })
      .catch(() => {
        // No valid refresh token — user must log in
      })
      .finally(() => setReady(true));
  }, []);

  if (!ready) {
    return (
      <div className="min-h-screen flex items-center justify-center">
        <div className="h-6 w-6 border-2 border-gray-300 border-t-gray-700 rounded-full animate-spin" />
      </div>
    );
  }

  return (
    <QueryClientProvider client={queryClient}>
      <RouterProvider router={buildRouter(role)} />
      <Toaster position="top-right" richColors />
    </QueryClientProvider>
  );
}

export default App;
