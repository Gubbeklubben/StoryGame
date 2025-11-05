import type { FC } from 'react';
import { useEffect } from 'react';
import { Navigate, Outlet } from 'react-router-dom';
import { useAuth } from './AuthContext';
import { useLoader } from '../loader/LoaderContext';

interface ProtectedRouteProps {
    role?: string;
}

const ProtectedRoute: FC<ProtectedRouteProps> = ({ role }) => {
    const { token, isLoading, isAdmin } = useAuth();
    const { showLoader, hideLoader } = useLoader();

    useEffect(() => {
        if (isLoading) showLoader();
        else hideLoader();
        return () => { hideLoader(); };
    }, [isLoading, showLoader, hideLoader]);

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
