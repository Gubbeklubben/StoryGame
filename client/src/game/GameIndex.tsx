
import { useEffect, useState } from 'react';
import type { StoryMinimalDto, GameStateDto } from '@/api';
import StoryList from '../shared/StoryList';
import * as SharedService from '../shared/SharedService';
import { getCurrentGameState } from './GameService';
import ContinueGameBanner from './ContinueGameBanner';

export const GameIndex = () => {
    const [stories, setStories] = useState<StoryMinimalDto[]>([]);
    const [gameState, setGameState] = useState<GameStateDto | null>(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        const load = async () => {
            try {
                // Load stories and check for existing game state simultaneously
                const [storiesData, existingGameState] = await Promise.allSettled([
                    SharedService.fetchStories(),
                    getCurrentGameState()
                ]);
                
                // Handle stories result
                if (storiesData.status === 'fulfilled') {
                    setStories(storiesData.value);
                } else {
                    console.error('Failed to load stories:', storiesData.reason);
                    setError(`Failed to get list of stories: ${storiesData.reason instanceof Error ? storiesData.reason.message : storiesData.reason}`);
                }
                
                // Handle game state result (don't show error if no game state exists)
                if (existingGameState.status === 'fulfilled') {
                    const gameStateValue = existingGameState.value;
                    // Only show continue banner if game has actual story choices (i.e., hasn't ended)
                    // Ended games have empty choices array and show hardcoded "New Game"/"Home" links instead
                    if (gameStateValue.choices && gameStateValue.choices.length > 0) {
                        setGameState(gameStateValue);
                    } else {
                        setGameState(null); // Game has ended, don't show continue banner
                    }
                } else {
                    // No existing game state is fine, user hasn't started a game yet
                    setGameState(null);
                }
            } catch (err) {
                console.error(err);
                setError(`Failed to load page: ${err instanceof Error ? err.message : err}`);
            } finally {
                setLoading(false);
            }
        };
        load();
    }, []);

    const handleDismissContinue = () => {
        setGameState(null);
    };

    if (loading) {
        return <div className="container"><p className="text-muted">Loading stories…</p></div>;
    }

    if (error) {
        return <div className="container"><div className="alert alert-danger">{error}</div></div>;
    }

    return (
        <>
            {gameState && (
                <ContinueGameBanner 
                    gameState={gameState} 
                    onDismiss={handleDismissContinue}
                />
            )}
            <StoryList
                stories={stories}
                mode="game"
                heading="Available Stories"
                emptyMessage="No stories available."
            />
        </>
    );
}

export default GameIndex;