import { Routes, Route, Outlet } from 'react-router-dom';

import Navbar from './shared/Navbar';
import Home from './home/Home';
import Game from './game/Game';
import BuildRoutes from './build/BuildRoutes';
import LoginPage from './auth/LoginPage';
import RegisterPage from './auth/RegisterPage';
import Logout from './auth/Logout';
import ProtectedRoute from './auth/ProtectedRoute';
import PageNotFound from './shared/PageNotFound';

const AppLayout = () => {
    return (
        <div>
            <Navbar />
            <main className="container-fluid mt-2">
                <Outlet />
            </main>
        </div>
    );
};

const App = () => {
    return (
        <Routes>
            <Route element={<AppLayout />}>
                <Route index element={<Home />} />

                <Route path="game/*" element={<Game />} />

                {/* Auth Routes */}
                <Route path="login" element={<LoginPage />} />
                <Route path="register" element={<RegisterPage />} />
                <Route path="logout" element={<Logout />} />
                
                {/* Protected Build Route */}
                <Route element={<ProtectedRoute role="Admin" />}>
                    <Route path="build/*" element={<BuildRoutes />} />
                </Route>

                <Route path="*" element={<PageNotFound />} />
            </Route>
        </Routes>
    );
};

export default App;