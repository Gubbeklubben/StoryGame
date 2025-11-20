import React, { useState } from 'react';
import type { StoryMinimalDto } from '@/api';
import { useNavigate } from 'react-router-dom';
import { startGame } from '../game/GameService';
import { ApiError } from '../utils/apiFetch';
import { ErrorBanner } from './AlertBanner';

type Props = {
    story: StoryMinimalDto;
    mode: 'game' | 'build';
};

const StoryCard: React.FC<Props> = ({ story, mode }) => {
    const [error, setError] = useState<string | null>(null);
    const { storyId, title, description } = story;
    const navigate = useNavigate();

    const handlePlay = async () => {
        setError(null);
        try {
            await startGame(storyId);
            navigate('/game/current-act');
        } catch (err) {
            console.error(err);
            setError(`Failed to start game: ${err instanceof Error ? err.message : err}`);

            // If user not authenticated, redirect to login page            
            if (err instanceof ApiError && err.status === 401) {
                navigate('/login', { state: { error: 'You must log in to play.' } });
            }
        }
    };

    const handleEdit = () => {
        navigate(`/build/stories/${storyId}`);
    };

    return (
        <div
            className="card h-100 col-md-6 story-list-card text-decoration-none"
            role="article"
            aria-labelledby={`story-${storyId}-title`}
            data-story-id={storyId}
        >
            <div className="card-body d-flex flex-column text-center">
                {error && <ErrorBanner message={error} />}
                <h5 id={`story-${storyId}-title`}>{title}</h5>
                <p id={`story-${storyId}-desc`} className="small">{description}</p>
                <div className="mt-auto text-center">
                    {mode === 'game' ? (
                        <button
                            type="button"
                            className="btn btn-warning btn-play"
                            aria-label={`Play ${title}`}
                            aria-describedby={`story-${storyId}-desc`}
                            onClick={handlePlay}
                        >
                            Play
                        </button>
                    ) : (
                        <button
                            type="button"
                            className="btn btn-primary"
                            aria-label={`Edit ${title}`}
                            aria-describedby={`story-${storyId}-desc`}
                            onClick={handleEdit}
                        >
                            Edit
                        </button>
                    )}
                </div>
            </div>
        </div>
    );
};

export default StoryCard;
