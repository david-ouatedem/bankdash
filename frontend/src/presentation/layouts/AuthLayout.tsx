import { Outlet } from 'react-router-dom';

export function AuthLayout() {
  return (
    <div className="min-h-screen flex items-center justify-center bg-gray-50">
      <div className="w-full max-w-md">
        <div className="mb-8 text-center">
          <h1 className="text-2xl font-semibold tracking-tight">BankDash</h1>
          <p className="text-sm text-gray-500 mt-1">Internal Banking Dashboard</p>
        </div>
        <Outlet />
      </div>
    </div>
  );
}
