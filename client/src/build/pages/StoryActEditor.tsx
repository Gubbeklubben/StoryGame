import { useEffect, useState, useRef, useCallback } from 'react';
import { useLocation, useNavigate, useParams } from 'react-router-dom';
import { addChoice, deleteChoice, getStoryAct, updateChoice, updateStoryAct } from '../BuildService';
import type { StoryActFullDto, UpdateChoiceDto, UpdateStoryActDto } from '@/api';
import StoryActEditorView from './StoryActEditorView';
import type { NonNullPartial } from '@/types/utils';
import { useBuildContext } from '../BuildContext';

const StoryActEditor = () => {
    const params = useParams();
    const storyId = Number(params.storyId);
    const storyActId = Number(params.storyActId);
    const navigate = useNavigate();
    const location = useLocation();
    const {onDeleteStoryAct} = useBuildContext();

    const [act, setAct] = useState<StoryActFullDto | null>(null);
    const [loading, setLoading] = useState<boolean>(true);
    const [error, setError] = useState<string | null>(null);

    // Debouncing refs for choice updates
    const choiceDebounceRef = useRef<Map<number, ReturnType<typeof setTimeout>>>(new Map());
    const choicePendingUpdates = useRef<Map<number, NonNullPartial<UpdateChoiceDto>>>(new Map());
    
    // Debouncing refs for story act updates (title/description)
    const storyActDebounceRef = useRef<ReturnType<typeof setTimeout> | null>(null);
    const storyActPendingUpdates = useRef<NonNullPartial<UpdateStoryActDto>>({});

    const fetchData = async () => {
        try {
            setLoading(true);
            const data = await getStoryAct(storyId, storyActId);
            setAct(data);
        } catch (err) {
            setError(`Failed to fetch story act: ${err instanceof Error ? err.message : err}`);
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        const initialAct = location.state?.act;
        if (initialAct) {
            setAct(initialAct);
            setLoading(false);
            return;
        }
        
        fetchData();
    }, [storyId, storyActId]);

    // Cleanup timeouts on unmount
    useEffect(() => {
        return () => {
            choiceDebounceRef.current.forEach(timeout => clearTimeout(timeout));
            choiceDebounceRef.current.clear();
            choicePendingUpdates.current.clear();
            
            if (storyActDebounceRef.current) {
                clearTimeout(storyActDebounceRef.current);
            }
        };
    }, []);

    const handleUpdateChoice = useCallback(async (choiceId: number, patch: NonNullPartial<UpdateChoiceDto>) => {
        try {
            // Immediately update UI state
            setAct(prev => ({
                ...prev!,
                choices: prev!.choices.map(choice =>
                    choice.choiceId === choiceId
                        ? { ...choice, ...patch }
                        : choice
                ),
            }));

            // Accumulate changes for this specific choice
            const currentPending = choicePendingUpdates.current.get(choiceId) || {};
            choicePendingUpdates.current.set(choiceId, { ...currentPending, ...patch });

            // Clear existing timeout for this choice
            const existingTimeout = choiceDebounceRef.current.get(choiceId);
            if (existingTimeout) {
                clearTimeout(existingTimeout);
            }

            // Set new timeout for this choice
            const newTimeout = setTimeout(async () => {
                const updates = choicePendingUpdates.current.get(choiceId);
                choicePendingUpdates.current.delete(choiceId);
                choiceDebounceRef.current.delete(choiceId);
                
                if (updates) {
                    try {
                        await updateChoice(storyId, storyActId, choiceId, updates);
                    } catch (err) {
                        setError(`Failed to update choice: ${err instanceof Error ? err.message : err}`);
                    }
                }
            }, 500);

            choiceDebounceRef.current.set(choiceId, newTimeout);
        } catch (err) {
            setError(`Failed to update choice: ${err instanceof Error ? err.message : err}`);
        }
    }, [storyId, storyActId]);

    const handleUpdateStoryAct = useCallback(async (patch: NonNullPartial<UpdateStoryActDto>) => {
        try {
            // Immediately update UI state
            setAct(prev => ({...prev!, ...patch}));
            
            // Accumulate changes for debounced API call
            storyActPendingUpdates.current = { ...storyActPendingUpdates.current, ...patch };
            
            // Clear existing timeout
            if (storyActDebounceRef.current !== null) {
                clearTimeout(storyActDebounceRef.current);
            }
            
            // Set new timeout for 500ms
            storyActDebounceRef.current = setTimeout(async () => {
                const updates = { ...storyActPendingUpdates.current };
                storyActPendingUpdates.current = {}; // Clear pending updates
                
                try {
                    await updateStoryAct(storyId, storyActId, updates);
                } catch (err) {
                    setError(`Failed to update story act: ${err instanceof Error ? err.message : err}`);
                }
            }, 500);
        } catch (err) {
            setError(`Failed to update story act: ${err instanceof Error ? err.message : err}`);
        }
    }, [storyId, storyActId]);

    const handleDeleteStoryAct = async () => {
        try {
            await onDeleteStoryAct(storyActId);
            // Redirect to story overview page after deletion
            navigate(`/build/stories/${storyId}`, { state: { message: 'Story act deleted.' } });
        } catch (err) {
            setError(`Failed to delete: ${err instanceof Error ? err.message : err}`);
        }
    };

    const handleAddChoice = async () => {
        if (!act) return;
        try {
            const choice = await addChoice(storyId, storyActId, `Choice ${act.choices.length + 1}`);
            setAct(prev => ({ ...prev!, choices: [...prev!.choices, choice] }))
        } catch (err) {
            setError(`Failed to add choice: ${err instanceof Error ? err.message : err}`);
        }
    };

    const handleDeleteChoice = async (choiceId: number) => {
        const previousAct = act;
        try {
            setAct(prev => ({
                ...prev!,
                choices: prev!.choices.filter(choice =>
                    choice.choiceId !== choiceId
                )
            }))
            await deleteChoice(storyId, storyActId, choiceId);
        } catch (err) {
            setError(`Failed to delete choice: ${err instanceof Error ? err.message : err}`);
            setAct(previousAct); // rollback
        }
    };

    if (loading) {
        return <div>Loading story act…</div>;
    }

    if (error) {
        return <div className="alert alert-danger">{error}</div>;
    }

    if (!act) {
        return <div>Story Act not found.</div>;
    }

    return (
        <StoryActEditorView
            act={act}
            onUpdateAct={handleUpdateStoryAct}
            onDeleteAct={handleDeleteStoryAct}
            onAddChoice={handleAddChoice}
            onUpdateChoice={handleUpdateChoice}
            onDeleteChoice={handleDeleteChoice}
        />
    );
};

export default StoryActEditor;