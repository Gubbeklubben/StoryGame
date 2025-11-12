import { Routes, Route } from 'react-router-dom';
import StoryList from '../shared/StoryList';
import CurrentAct from './CurrentAct';
import PageNotFound from '../shared/PageNotFound';
import ProtectedRoute from '../auth/ProtectedRoute';
import * as SharedService from '../shared/SharedService';

const Game = () => {
    return (
        <Routes>
            <Route index element={<StoryList fetchStories={SharedService.fetchStories} />} />
            
            <Route element={<ProtectedRoute />}>
                <Route path="current-act" element={<CurrentAct />} />
            </Route>

            <Route path="*" element={<PageNotFound />} />
        </Routes>
    );
};

export default Game;