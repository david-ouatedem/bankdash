import type { AuthUser } from '@/domain/entities/User';
import type { UserRole } from '@/domain/enums/UserRole';

// Decode JWT payload without a library
function decodeJwt(token: string): Record<string, unknown> {
  try {
    const base64 = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/');
    return JSON.parse(atob(base64));
  } catch {
    return {};
  }
}

export const AuthService = {
  decodeToken: (token: string): { email: string | null; role: UserRole | null } => {
    const payload = decodeJwt(token);
    const role = (payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role']
                  || payload['role']) as string | undefined;
    const email = (payload['email']
                   || payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress']
                   || payload['sub']) as string | undefined;
    return { email: email ?? null, role: (role as UserRole) ?? null };
  },

  getRoleFromToken: (token: string): UserRole | null => {
    const payload = decodeJwt(token);
    const role = (payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role']
                  || payload['role']) as string | undefined;
    return (role as UserRole) ?? null;
  },

  isExpired: (token: string): boolean => {
    const payload = decodeJwt(token);
    if (!payload.exp) return true;
    return Date.now() >= (payload.exp as number) * 1000;
  },

  buildAuthUser: (data: { accessToken: string; email: string; firstName: string; lastName: string; role: string }): AuthUser => ({
    accessToken: data.accessToken,
    email: data.email,
    firstName: data.firstName,
    lastName: data.lastName,
    role: data.role as UserRole,
  }),
};
