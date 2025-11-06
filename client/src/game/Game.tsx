import { Routes, Route } from 'react-router-dom';
import StoryList from './StoryList.tsx';
import CurrentAct from './CurrentAct.tsx';

const Game = () => {
    return (
        <Routes>
            <Route index element={<StoryList />} />
            <Route path="current-act" element={<CurrentAct />} />
        </Routes>
    );
};

export default Game;