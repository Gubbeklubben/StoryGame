import { useEffect, useState } from 'react';
import type { Story } from '../types/game';
import * as GameService from './GameService';
import StoryCard from '../shared/StoryCard';

const StoryList = () => {
    const [stories, setStories] = useState<Story[]>([]);
    const [loading, setLoading] = useState<boolean>(true);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        const fetchStoriesData = async () => {
            setLoading(true);
            setError(null);
            try {
                const data = await GameService.fetchStories();
                setStories(data);
                console.log('Fetched stories:', data);
            } catch (err) {
                console.error(err);
                setError(`Failed to get stories: ${err instanceof Error ? err.message : err}`);
            } finally {
                setLoading(false);
            }
        };

        fetchStoriesData();
    }, [])

    if (loading) {
        // Global loader handles the overlay; return null to avoid duplicates
        return null;
    }

    if (error) {
        return <div className="container text-center mt-5 alert alert-danger">{error}</div>;
    }

    return (
        <div className="container">
            <div className="home-container rounded-3 story-list" id="active-content-anchor" role="list">
                <h2 className="py-4 text-center text-outline">Available Stories</h2>

                <div className="row justify-content-center g-3 mt-1 mb-3">
                    {stories.length === 0 ?
                        <p>No stories available.</p>
                        :
                        stories.map((story) => {
                            return (
                                <StoryCard key={story.storyId} story={story} />
                            );
                        })
                    }
                </div>
            </div>
        </div>
    );
}

export default StoryList;