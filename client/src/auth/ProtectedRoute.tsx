import type { FC } from 'react';
import { Navigate, Outlet } from 'react-router-dom';
import { useAuth } from './AuthContext';

interface ProtectedRouteProps {
    role?: string;
}

const ProtectedRoute: FC<ProtectedRouteProps> = ({ role }) => {
    const { token, isLoading, isAdmin } = useAuth();

    if (isLoading) {
        // Global loader is shown via LoaderProvider; avoid rendering a local loader
        return null;
    }

    if (!token) {
        return <Navigate to="/login" replace />;
    }

    // If route requires role 'Admin' and user is not admin, then redirect to home
    // TODO: Can we show some kind of 'Access denied' error instead of silently redirecting?
    if (role === 'Admin' && !isAdmin) {
        return <Navigate to="/" replace />;
    }

    return <Outlet />;
};

export default ProtectedRoute;
