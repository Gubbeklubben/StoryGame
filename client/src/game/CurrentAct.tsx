import { useEffect, useState } from 'react';
import type { ChoiceMinimalDto, GameStateDto } from '@/api';
import { getCurrentGameState, executeChoice } from './GameService';
import CurrentActView from './CurrentActView';

/**
 * This is the "smart" container component for the game screen.
 * It fetches data, manages state, and handles game logic.
 */
const CurrentAct = () => {
    const [act, setAct] = useState<GameStateDto | null>(null);
    const [loading, setLoading] = useState<boolean>(true);
    const [error, setError] = useState<string | null>(null);
    
    useEffect(() => {
        const getData = async () => {
            try {
                const gameState = await getCurrentGameState();
                setAct(gameState);
            } catch (err) {
                console.error(err);
                setError(`Failed to get current game state: ${err instanceof Error ? err.message : err}`);
            } finally {
                setLoading(false);
            }
        }

        getData();
    }, [])

    /**
     * This function is passed down to CurrentActDisplay.
     * It's called when a choice button is clicked.
     */
    const handleChoiceSelected = async (choice: ChoiceMinimalDto) => {
        setLoading(true);
        setError(null);

        try {
            const nextAct = await executeChoice(choice);
            setAct(nextAct);
        } catch (err) {
            console.error(err);
            setError(`Failed to execute choice: ${err instanceof Error ? err.message : err}`);
        } finally {
            setLoading(false);
        }
    };

    if (loading) {
        // Global loader will be displayed by LoaderProvider; avoid duplicate local loader
        return null;
    }

    if (error) {
        return <div className="container text-center mt-5 alert alert-danger">{error}</div>;
    }

    if (!act) {
        return <div className="container text-center mt-5 alert alert-danger">No active game state found.</div>;
    }

    return (
        <CurrentActView
            act={act}
            onChoiceSelected={handleChoiceSelected}
        />
    );
};

export default CurrentAct;