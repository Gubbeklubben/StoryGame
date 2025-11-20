import { useEffect, useState } from 'react';
import { useLocation, useNavigate, useParams } from 'react-router-dom';
import { getStory, updateStory, deleteStory } from '../BuildService';
import type { StoryFullDto, UpdateStoryDto } from '@/api';
import type { NonNullPartial } from '@/types/utils';
import StorySettingsEditorView from './StorySettingsEditorView';
import { useBuildContext } from '../BuildContext';
import { useDebounce } from '@/shared/hooks/useDebounce';
import { ErrorBanner } from '@/shared/AlertBanner';

const StorySettingsEditor = () => {
    const storyId = Number(useParams().storyId);
    const {acts, loading: buildContextLoading, error: buildContextError} = useBuildContext();

    const [story, setStory] = useState<StoryFullDto | null>(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    const navigate = useNavigate();
    const location = useLocation();
    const successMessage = location.state?.message;

    const fetchData = async () => {
        setLoading(true);
        setError(null);
        try {
            const data = await getStory(storyId);
            setStory(data);
        } catch (err) {
            console.error(err);
            setError(`Failed to get story: ${err instanceof Error ? err.message : err}`);
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        const initialStory = location.state?.story;
        if (initialStory) {
            setStory(initialStory);
            setLoading(false);
            return;
        }
            
        fetchData();
    }, [storyId]);

    // Debounced API update function
    const debouncedUpdateStory = useDebounce(async (updates: UpdateStoryDto) => {
        setError(null);
        try {
            await updateStory(storyId, updates);
        } catch (err) {
            console.error(err);
            setError(`Failed to update story settings: ${err instanceof Error ? err.message : err}`);
        }
    }, 500);

    const handleUpdate = (patch: NonNullPartial<UpdateStoryDto>) => {
        // Immediately update UI state
        setStory(prev => ({...prev!, ...patch}));
        
        // Trigger debounced API call
        debouncedUpdateStory(patch);
    };

    const handleDelete = async () => {
        if (!confirm('Are you sure you want to delete this Story? This action cannot be undone.')) return;
        setError(null);
        try {
            await deleteStory(storyId);
            navigate('/build');
        } catch (err) {
            console.error(err);
            setError(`Failed to delete story: ${err instanceof Error ? err.message : err}`);
        }
    };

    if (loading || buildContextLoading) {
        return <div className="container"><p className="text-muted">Loading story…</p></div>;
    }

    if (!story) {
        return <div className="container"><p className="text-muted">Story not found.</p></div>;
    }

    return <>
        {(error || buildContextError) &&
            <ErrorBanner message={
                [buildContextError, error].filter(Boolean) as string[]
            } />
        }
        <StorySettingsEditorView
            story={story}
            acts={acts}
            onUpdate={handleUpdate}
            onDelete={handleDelete}
            successMessage={successMessage}
        />
    </>;
};

export default StorySettingsEditor;