import type { FC } from 'react';
import { Navigate, Outlet } from 'react-router-dom';
import { useAuth } from './AuthContext';

interface ProtectedRouteProps {
    role?: string;
}

const ProtectedRoute: FC<ProtectedRouteProps> = ({ role }) => {
    const { isLoading, isLoggedIn, roles } = useAuth();

    if (isLoading) {
        // Global loader is shown via LoaderProvider; avoid rendering a local loader
        return null;
    }

    if (!isLoggedIn) {
        return <Navigate to="/login" replace state={{
            error: 'You must log in to access this page.'
        }} />;
    }

    // If route requires a role that user doesn't have, then redirect to login
    if (role && !roles.includes(role)) {
        return <Navigate to="/login" replace state={{
            error: 'You do not have access to this page. Try logging in with a different account.'
        }} />;
    }

    return <Outlet />;
};

export default ProtectedRoute;
