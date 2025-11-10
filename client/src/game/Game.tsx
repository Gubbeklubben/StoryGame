import { Routes, Route } from 'react-router-dom';
import StoryList from './StoryList';
import CurrentAct from './CurrentAct';
import PageNotFound from '../shared/PageNotFound';
import ProtectedRoute from '../auth/ProtectedRoute';

const Game = () => {
    return (
        <Routes>
            <Route index element={<StoryList />} />
            
            <Route element={<ProtectedRoute />}>
                <Route path="current-act" element={<CurrentAct />} />
            </Route>

            <Route path="*" element={<PageNotFound />} />
        </Routes>
    );
};

export default Game;