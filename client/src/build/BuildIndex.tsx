import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import StoryList from '../shared/StoryList';
import * as SharedService from '../shared/SharedService';
import * as BuildService from './BuildService';

const BuildIndex = () => {
    const [isCreating, setIsCreating] = useState(false);
    const [error, setError] = useState<string | null>(null);
    const navigate = useNavigate();

    const handleCreateStory = async () => {
        setIsCreating(true);
        setError(null);
        
        try {
            const newStory = await BuildService.createStory({
                title: 'New Story',
                description: 'A new adventure awaits...'
            });
            
            // Navigate to the newly created story's edit page
            navigate(`/build/stories/${newStory.storyId}`);
        } catch (err) {
            console.error('Failed to create story:', err);
            setError(`Failed to create story: ${err instanceof Error ? err.message : err}`);
        } finally {
            setIsCreating(false);
        }
    };

    return (
        <div className="container">
            {error && <div className="alert alert-danger mt-3" role="alert">{error}</div>}
            
            <div className="d-flex justify-content-center mb-3 mt-3">
                <button 
                    className="btn btn-success btn-lg"
                    onClick={handleCreateStory}
                    disabled={isCreating}
                >
                    {isCreating ? 'Creating...' : '+ New Story'}
                </button>
            </div>

            <StoryList 
                fetchStories={SharedService.fetchStories}
                mode="build"
                heading="Your Stories"
                emptyMessage="No stories available. Create your first story to get started!"
            />
        </div>
    );
};

export default BuildIndex;
