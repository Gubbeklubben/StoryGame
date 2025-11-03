import { Routes, Route, Outlet } from 'react-router-dom';

import Navbar from './shared/Navbar.tsx';
import Home from './home/Home.tsx';
import Game from './game/Game.tsx';
import Build from './build/Build.tsx';
import ChooserLayout from './layouts/ChooserLayout';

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

                <Route path="build/*" element={<Build />} />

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