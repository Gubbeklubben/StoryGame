import { useEffect, useState, useRef, useCallback } from 'react';
import { useLocation, useNavigate, useParams } from 'react-router-dom';
import { getStory, updateStory, deleteStory } from '../BuildService';
import type { StoryFullDto, UpdateStoryDto } from '@/api';
import type { NonNullPartial } from '@/types/utils';
import StorySettingsEditorView from './StorySettingsEditorView';
import { useBuildContext } from '../BuildContext';

const StorySettingsEditor = () => {
    const storyId = Number(useParams().storyId);
    const {storyActs} = useBuildContext();

    const [story, setStory] = useState<StoryFullDto | null>(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    const navigate = useNavigate();
    const location = useLocation();
    const successMessage = location.state?.message;

    // Debouncing refs
    const debounceRef = useRef<ReturnType<typeof setTimeout> | null>(null);
    const pendingUpdates = useRef<NonNullPartial<UpdateStoryDto>>({});

    const fetchData = async () => {
        try {
            setLoading(true);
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

    // Cleanup timeout on unmount
    useEffect(() => {
        return () => {
            if (debounceRef.current !== null) {
                clearTimeout(debounceRef.current);
            }
        };
    }, []);

    const handleUpdate = useCallback((patch: NonNullPartial<UpdateStoryDto>) => {
        try {
            // Immediately update UI state
            setStory(prev => ({...prev!, ...patch}));
            
            // Accumulate changes for debounced API call
            pendingUpdates.current = { ...pendingUpdates.current, ...patch };
            
            // Clear existing timeout
            if (debounceRef.current !== null) {
                clearTimeout(debounceRef.current);
                debounceRef.current = null;
            }
            
            // Set new timeout for 500ms
            debounceRef.current = setTimeout(async () => {
                const updates = { ...pendingUpdates.current };
                pendingUpdates.current = {}; // Clear pending updates
                
                try {
                    await updateStory(storyId, updates);
                } catch (err) {
                    setError(`Failed to update story settings: ${err instanceof Error ? err.message : err}`);
                }
            }, 500);
        } catch (err) {
            setError(`Failed to update story settings: ${err instanceof Error ? err.message : err}`);
        }
    }, [storyId]);

    const handleDelete = async () => {
        if (!confirm('Are you sure you want to delete this Story? This action cannot be undone.')) return;
        try {
            await deleteStory(storyId);
            navigate('/build');
        } catch (err) {
            console.error(err);
            setError(`Failed to delete story: ${err instanceof Error ? err.message : err}`);
        }
    };

    if (loading) {
        return <div className="container"><p className="text-muted">Loading story…</p></div>;
    }

    if (error) {
        return <div className="container"><div className="alert alert-danger">{error}</div></div>;
    }

    if (!story) {
        return <div className="container"><p className="text-muted">Story not found…</p></div>;
    }

    return (
        <StorySettingsEditorView
            story={story}
            storyActs={storyActs}
            onUpdate={handleUpdate}
            onDelete={handleDelete}
            successMessage={successMessage}
        />
    );
};

export default StorySettingsEditor;