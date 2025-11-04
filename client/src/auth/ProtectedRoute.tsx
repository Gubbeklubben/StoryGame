import type { FC } from 'react';
import { Navigate, Outlet } from 'react-router-dom';
import { useAuth } from './AuthContext';
import Loader from '../shared/Loader';

interface ProtectedRouteProps {
    role?: string;
}

const ProtectedRoute: FC<ProtectedRouteProps> = ({ role }) => {
    const { token, isLoading, isAdmin } = useAuth();

    if (isLoading) {
        return <Loader visible={true} message="Checking authentication..." />;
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
