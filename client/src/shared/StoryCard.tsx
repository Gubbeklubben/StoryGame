import React from 'react';
import type { Story } from '../types';

type Props = {
    story: Story;
};

const StoryCard: React.FC<Props> = ({ story }) => {
    const { storyId, title, description } = story;

    return (
        <div
            className="card h-100"
            role="article"
            aria-labelledby={`story-${storyId}-title`}
            data-story-id={storyId}
        >
            <div className="card-body d-flex flex-column text-center">
                <h5 id={`story-${storyId}-title`}>{title}</h5>
                <p id={`story-${storyId}-desc`} className="small">{description}</p>
                <div className="mt-auto text-center">
                    {/* Keep a plain POST form to preserve server-side StartGame behavior */}
                    <form action="/Game/StartGame" method="post">
                        <input type="hidden" name="storyId" value={String(storyId)} />
                        <button
                            type="submit"
                            className="btn btn-warning"
                            aria-label={`Play ${title}`}
                            aria-describedby={`story-${storyId}-desc`}
                        >
                            Play
                        </button>
                    </form>
                </div>
            </div>
        </div>
    );
};

export default StoryCard;