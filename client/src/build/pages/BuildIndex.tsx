import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import StoryList from '../../shared/StoryList';
import * as SharedService from '../../shared/SharedService';
import * as BuildService from '../BuildService';
import type { StoryMinimalDto } from '@/api';

const BuildIndex = () => {
    const [isCreating, setIsCreating] = useState(false);
    const [stories, setStories] = useState<StoryMinimalDto[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    
    const [searchQuery, setSearchQuery] = useState(''); 
    
    const navigate = useNavigate();

    useEffect(() => {
        const load = async () => {
            try {
                const data = await SharedService.fetchStories();
                setStories(data);
            } catch (err) {
                console.error(err);
                setError(`Failed to get list of stories: ${err instanceof Error ? err.message : err}`);
            } finally {
                setLoading(false);
            }
        };
        load();
    }, []);

    const filteredStories = stories.filter(story => 
        story.title.toLowerCase().includes(searchQuery.toLowerCase()) || 
        (story.description && story.description.toLowerCase().includes(searchQuery.toLowerCase()))
    );

    const handleCreateStory = async () => {
        setIsCreating(true);
        setError(null);

        try {
            const story = await BuildService.createStory({
                title: 'New Story',
                description: 'A new adventure awaits...'
            });
            navigate(`/build/stories/${story.storyId}`, { state: { story } });
        } catch (err) {
            console.error('Failed to create story:', err);
            setError(`Failed to create story: ${err instanceof Error ? err.message : err}`);
        } finally {
            setIsCreating(false);
        }
    };

    if (loading) {
        return <div className="container"><p className="text-muted">Loading stories…</p></div>;
    }

    if (error) {
        return <div className="container"><div className="alert alert-danger">{error}</div></div>;
    }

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

            <div className="mb-4">
                <input
                    type="text"
                    className="form-control"
                    placeholder="Search stories by title or description..."
                    value={searchQuery}
                    onChange={(e) => setSearchQuery(e.target.value)}
                />
            </div>

            <StoryList
                stories={filteredStories} 
                mode="build"
                heading="Your Stories"
                emptyMessage={
                    searchQuery 
                    ? "No stories match your search." 
                    : "No stories available. Create your first story to get started!"
                }
            />
        </div>
    );
};

export default BuildIndex;