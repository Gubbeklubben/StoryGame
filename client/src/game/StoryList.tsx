import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
// ChooserCards moved to AppLayout to avoid unmounting when navigating between Home and Game
import type { Story } from "../types/game";
import * as GameService from "./GameService.tsx";
import StoryCard from "../shared/StoryCard.tsx";
import { useLoader } from '../loader/LoaderContext';

const StoryList = () => {
    const [stories, setStories] = useState<Story[]>([]);
    const [loading, setLoading] = useState<boolean>(true);
    const [error, setError] = useState<string | null>(null);
    
    const { showLoader, hideLoader } = useLoader();

    useEffect (() => {
        const fetchStoriesData = async () => {
            setLoading(true);
            setError(null);
            showLoader();
            try {
                const data = await GameService.fetchStories();
                setStories(data);
                console.log('Fetched stories:', data);
            } catch (err) {
                setError('Failed to fetch stories');
                console.log(err);
            } finally {
                hideLoader();
                setLoading(false);
            }
        };

        fetchStoriesData();
    }, [showLoader, hideLoader])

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
                                <Link 
                                    key={story.storyId} 
                                    to={`/game/${story.storyId}`} 
                                    className="col-md-6 story-list-card text-decoration-none" 
                                    role="listitem" 
                                    data-title={story.title}
                                >
                                    <StoryCard story={story} />
                                </Link>
                            );
                        })
                    }
                </div>
            </div>
        </div>
    );
}

export default StoryList;