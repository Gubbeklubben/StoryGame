import { Routes, Route } from 'react-router-dom';
import StoryList from './StoryList';
import CurrentAct from './CurrentAct';
import PageNotFound from '../shared/PageNotFound';

const Game = () => {
    return (
        <Routes>
            <Route index element={<StoryList />} />
            <Route path="current-act" element={<CurrentAct />} />
            <Route path="*" element={<PageNotFound />} />
        </Routes>
    );
};

export default Game;