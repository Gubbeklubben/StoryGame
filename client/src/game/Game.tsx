import React from 'react';
import { Routes, Route } from 'react-router-dom';
import StoryList from './StoryList.tsx';
import CurrentAct from './CurrentAct.tsx';

const Game = () => {
  return (
    <Routes>
      {/* 'index' renders at the parent's path ("/game") 
      */}
      <Route index element={<StoryList />} />
      
      {/* ':id' renders at "/game/:id" (e.g., /game/1)
      */}
      <Route path=":id" element={<CurrentAct />} />
    </Routes>
  );
};

export default Game;