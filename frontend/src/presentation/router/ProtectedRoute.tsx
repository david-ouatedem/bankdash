import { Navigate, Outlet } from 'react-router-dom';
import { AccessTokenStore } from '@/application/services/AccessTokenStore';
import type { UserRole } from '@/domain/enums/UserRole';
import { ROUTES } from './routes';

interface Props {
  allowedRoles?: UserRole[];
  currentRole?: UserRole | null;
}

export function ProtectedRoute({ allowedRoles, currentRole }: Props) {
  const token = AccessTokenStore.get();

  if (!token) {
    return <Navigate to={ROUTES.LOGIN} replace />;
  }

  if (allowedRoles && currentRole && !allowedRoles.includes(currentRole)) {
    return <Navigate to={ROUTES.DASHBOARD} replace />;
  }

  return <Outlet />;
}
