import { Routes, Route } from 'react-router-dom';
import StoryList from './StoryList';
import CurrentAct from './CurrentAct';

const Game = () => {
    return (
        <Routes>
            <Route index element={<StoryList />} />
            <Route path="current-act" element={<CurrentAct />} />
        </Routes>
    );
};

export default Game;