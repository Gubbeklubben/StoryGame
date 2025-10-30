import React, { useEffect } from "react";
import ChooserCards from "../shared/ChooserCards";
import type { Story } from "../types/game";
import * as GameService from "./GameService";

const StoryList = () => {
    const [stories, setStories] = React.useState<Story[]>([]);
    const [loading, setLoading] = React.useState<boolean>(true);
    const [error, setError] = React.useState<string | null>(null);
    
    useEffect (() => {
        const fetchStories = async () => {
            try {
                const data = await GameService.fetchStories();
                setStories(data);
                console.log('Fetched stories:', data);
            } catch (err) {
                setError('Failed to fetch stories');
                console.log(err);
            } finally {
                setLoading(false);
            }
        };

        fetchStories();
    })
    return (
        <div className="container">
            <ChooserCards /> 

            <div className="home-container rounded-3 story-list" id="active-content-anchor" role="list">
                <h2 className="py-4 text-center text-outline">Available Stories</h2>

                <div className="row justify-content-center g-3 mt-1 mb-3">

                    if (loading) {
                        <p>Loading stories...</p>
                    } else if (error) {
                        <p>{error}</p>
                    } else if (stories.length === 0) {
                        <p>No stories available.</p>
                    } else {
                        stories.map((story) => {
                            return (
                                <div key={story.id} className="col-md-6 story-list-card" role="listitem" data-title={story.title}>
                                    <StoryCard story={story} />
                                </div>
                            );
                        })
                    }
                </div>
            </div>
        </div>
    );
}

export default StoryList