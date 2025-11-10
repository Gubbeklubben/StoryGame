import React from 'react';
import type { Story } from '../types';
import { useNavigate } from 'react-router-dom';
import { startGame } from '../game/GameService';

type Props = {
    story: Story;
};

const StoryCard: React.FC<Props> = ({ story }) => {
    const { storyId, title, description } = story;
    const navigate = useNavigate();

    const handlePlay = async () => {
        try {
            await startGame(storyId);
            navigate('/game/current-act');
        } catch (error) {
            console.error(error);
            // If user not authenticated, redirect to login page
            const e: any = error;
            if (e && e.status === 401) {
                navigate('/login', { state: { error: 'You must log in to play.' } });
                return;
            }

            alert('Unable to start game. Please try again.');
        }
    };

    return (
        <div
            className="card h-100 col-md-6 story-list-card text-decoration-none"
            role="article"
            aria-labelledby={`story-${storyId}-title`}
            data-story-id={storyId}
        >
            <div className="card-body d-flex flex-column text-center">
                <h5 id={`story-${storyId}-title`}>{title}</h5>
                <p id={`story-${storyId}-desc`} className="small">{description}</p>
                <div className="mt-auto text-center">
                    <button
                        type="button"
                        className="btn btn-warning"
                        aria-label={`Play ${title}`}
                        aria-describedby={`story-${storyId}-desc`}
                        onClick={handlePlay}
                    >
                        Play
                    </button>
                </div>
            </div>
        </div>
    );
};

export default StoryCard;
