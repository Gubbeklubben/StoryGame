import { Routes, Route, Outlet } from 'react-router-dom';

import Navbar from './shared/Navbar.tsx';
import Home from './home/Home.tsx';
import Game from './game/Game.tsx';
import Build from './build/Build.tsx';
import ChooserLayout from './layouts/ChooserLayout';
import LoginPage from './auth/LoginPage.tsx';
import RegisterPage from './auth/RegisterPage.tsx';
import Logout from './auth/Logout';
import ProtectedRoute from './auth/ProtectedRoute.tsx';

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
                <Route element={<ChooserLayout />}>
                    <Route index element={<Home />} />
                    <Route path="game/*" element={<Game />} />
                </Route>

                {/* Auth Routes */}
                <Route path="login" element={<LoginPage />} />
                <Route path="register" element={<RegisterPage />} />
                <Route path="logout" element={<Logout />} />

                {/* Protected Build Route */}
                <Route element={<ProtectedRoute role="Admin" />}>
                    <Route path="build/*" element={<Build />} />
                </Route>

                <Route path="*" element={
                    <div className="container mt-5 text-center">
                        <h2>404 - Page Not Found</h2>
                    </div>
                } />
            </Route>
        </Routes>
    );
};

export default App;