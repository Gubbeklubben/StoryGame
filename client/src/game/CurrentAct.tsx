import { useEffect, useState } from 'react';
import { useParams } from 'react-router-dom';
import type { Act, Choice } from '../types/act';
import { startGame, executeChoice } from './GameService.tsx';
import CurrentActDisplay from './CurrentActDisplay.tsx';
import Loader from '../shared/Loader.tsx';

/**
 * This is the "smart" container component for the game screen.
 * It fetches data, manages state, and handles game logic.
 */
const CurrentAct = () => {

    const { id } = useParams<{ id: string }>();
    const [act, setAct] = useState<Act | null>(null);
    const [loading, setLoading] = useState<boolean>(true);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        if (id) {
            setLoading(true);
            setError(null);

            startGame(id)
                .then(data => {
                    setAct(data);
                })
                .catch(err => {
                    console.error(err);
                    setError('Failed to start game. Please try again.');
                })
                .finally(() => {
                    setLoading(false);
                });
        }
    }, [id]);

    /**
     * This function is passed down to CurrentActDisplay.
     * It's called when a choice button is clicked.
     */
    const handleChoiceSelected = async (choice: Choice) => {
        if (!id) return;
        setLoading(true);
        setError(null);

        try {
            const nextAct = await executeChoice(choice);
            setAct(nextAct);
        } catch (err) {
            console.error(err);
            setError('Failed to make choice. Please reload and try again.');
        } finally {
            setLoading(false);
        }
    };

    if (loading) {
        return <Loader />;
    }

    if (error) {
        return <div className="container text-center mt-5 alert alert-danger">{error}</div>;
    }

    if (!act) {
        return <div className="container text-center mt-5">Story act not found.</div>;
    }

    return (
        <CurrentActDisplay
            act={act}
            onChoiceSelected={handleChoiceSelected}
        />
    );
};

export default CurrentAct;