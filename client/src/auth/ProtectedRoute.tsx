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

    if (role === 'admin' && !isAdmin) {
        return <Navigate to="/" replace />;
    }

    return <Outlet />;
};

export default ProtectedRoute;
