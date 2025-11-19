import { useEffect, useState } from 'react';
import { useLocation, useNavigate, useParams } from 'react-router-dom';
import { addChoice, deleteChoice, getStoryAct, updateChoice, updateStoryAct } from '../BuildService';
import type { StoryActFullDto, UpdateChoiceDto, UpdateStoryActDto } from '@/api';
import StoryActEditorView from './StoryActEditorView';
import type { NonNullPartial } from '@/types/utils';
import { useBuildContext } from '../BuildContext';
import { useDebounce, useDebounceById } from '@/shared/hooks/useDebounce';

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

    // Debounced API update functions
    const debouncedUpdateStoryAct = useDebounce(async (updates: UpdateStoryActDto) => {
        try {
            await updateStoryAct(storyId, storyActId, updates);
        } catch (err) {
            setError(`Failed to update story act: ${err instanceof Error ? err.message : err}`);
        }
    }, 500);

    const debouncedUpdateChoice = useDebounceById(async (choiceId: number, updates: UpdateChoiceDto) => {
        try {
            await updateChoice(storyId, storyActId, choiceId, updates);
        } catch (err) {
            setError(`Failed to update choice: ${err instanceof Error ? err.message : err}`);
        }
    }, 500);

    const handleUpdateStoryAct = (patch: NonNullPartial<UpdateStoryActDto>) => {
        // Immediately update UI state
        setAct(prev => ({...prev!, ...patch}));
        
        // Trigger debounced API call
        debouncedUpdateStoryAct(patch);
    };

    const handleUpdateChoice = (choiceId: number, patch: NonNullPartial<UpdateChoiceDto>) => {
        // Immediately update UI state
        setAct(prev => ({
            ...prev!,
            choices: prev!.choices.map(choice =>
                choice.choiceId === choiceId
                    ? { ...choice, ...patch }
                    : choice
            ),
        }));
        
        // Trigger debounced API call
        debouncedUpdateChoice(choiceId, patch);
    };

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