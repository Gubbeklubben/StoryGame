import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import SearchBar from '../../shared/SearchBar';
import StoryList from '../../shared/StoryList';
import { useStoryFilter } from '../../shared/hooks/useStoryFilter';
import * as SharedService from '../../shared/SharedService';
import * as BuildService from '../BuildService';
import type { StoryMinimalDto } from '@/api';

const BuildIndex = () => {
    const [isCreating, setIsCreating] = useState(false);
    const [stories, setStories] = useState<StoryMinimalDto[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    
    const navigate = useNavigate();
    const { searchQuery, setSearchQuery, filteredStories } = useStoryFilter(stories);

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

            <div className="d-flex justify-content-center mb-3">
                <button
                    className="btn btn-success btn-lg"
                    onClick={handleCreateStory}
                    disabled={isCreating}
                >
                    {isCreating ? 'Creating...' : '+ New Story'}
                </button>
            </div>
            
            <SearchBar 
                onSearchChange={setSearchQuery}
                placeholder="Search stories by title or description..."
            />
            
            <StoryList
                stories={filteredStories}
                mode="build"
                heading="Your Stories"
                emptyMessage={searchQuery.trim() ? "No stories match your search." : "No stories available. Create your first story to get started!"}
            />
        </div>
    );
};

export default BuildIndex;