import { Navigate, Outlet } from 'react-router-dom';
import { useAuthStore } from '../stores/authStore';

const ALLOWED_ROLES = ['Admin', 'BankManager', 'Teller'];

export default function ProtectedRoute() {
  const isAuthenticated = useAuthStore((s) => s.isAuthenticated);
  const role = useAuthStore((s) => s.user?.role);

  if (!isAuthenticated) {
    return <Navigate to="/login" replace />;
  }

  if (role && !ALLOWED_ROLES.includes(role)) {
    return <Navigate to="/login" replace />;
  }

  return <Outlet />;
}
