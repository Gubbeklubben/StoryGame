import { Routes, Route } from 'react-router-dom';
import CurrentAct from './CurrentAct';
import PageNotFound from '../shared/PageNotFound';
import ProtectedRoute from '../auth/ProtectedRoute';
import GameIndex from './GameIndex';

const Game = () => {
    return (
        <Routes>
            <Route index element={<GameIndex />} />

            <Route element={<ProtectedRoute />}>
                <Route path="current-act" element={<CurrentAct />} />
            </Route>

            <Route path="*" element={<PageNotFound />} />
        </Routes>
    );
};

export default Game;