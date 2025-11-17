import { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { addChoice, deleteChoice, deleteStoryAct, getStory, getStoryAct, updateChoice, updateStoryAct } from '../BuildService';
import type { StoryActFullDto, StoryActMinimalDto, UpdateChoiceDto, UpdateStoryActDto } from '@/api';
import StoryActEditorView from './StoryActEditorView';
import { BuildContext } from '../BuildContext';
import type { NonNullPartial } from '@/types/utils';

const StoryActEditor = () => {
    const params = useParams();
    const storyId = Number(params.storyId);
    const storyActId = Number(params.storyActId);
    const navigate = useNavigate();

    const [act, setAct] = useState<StoryActFullDto | null>(null);
    const [storyActsList, setStoryActsList] = useState<StoryActMinimalDto[]>([]);
    const [loading, setLoading] = useState<boolean>(true);
    const [error, setError] = useState<string | null>(null);

    const fetchStoryActs = async () => {
        try {
            setLoading(true);
            const [actData, storyData] = await Promise.all ([
                getStoryAct(storyId, storyActId), 
                getStory(storyId)
            ]);
            setAct(actData);
            setStoryActsList(storyData.storyActs);
        } catch (err) {
            setError(`Failed to fetch story act: ${err instanceof Error ? err.message : err}`);
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchStoryActs();
    }, [storyId, storyActId]);

    if (!act)
        return <div>Story Act not found.</div>;

    const handleUpdateStoryAct = async (patch: NonNullPartial<UpdateStoryActDto>) => {
        const previousAct = act;
        try {
            setAct(prev => ({...prev!, ...patch}));
            await updateStoryAct(storyId, storyActId, patch); //TODO: debounce
        } catch (err) {
            setError(`Failed to update story act: ${err instanceof Error ? err.message : err}`);
            setAct(previousAct); // rollback
        }
    };

    const handleDeleteStoryAct = async () => {
        try {
            await deleteStoryAct(storyId, storyActId);
            // Redirect to story overview page after deletion
            navigate(`/build/stories/${storyId}`, { state: { message: 'Story act deleted.' } });
        } catch (err) {
            setError(`Failed to delete: ${err instanceof Error ? err.message : err}`);
        }
    };

    const handleAddChoice = async () => {
        try {
            const choice = await addChoice(storyId, storyActId, `Choice ${act.choices.length + 1}`);
            setAct(prev => ({ ...prev!, choices: [...prev!.choices, choice] }))
        } catch (err) {
            setError(`Failed to add choice: ${err instanceof Error ? err.message : err}`);
        }
    };

    const handleUpdateChoice = async (choiceId: number, patch: NonNullPartial<UpdateChoiceDto>) => {
        const previousAct = act;
        try {
            setAct(prev => ({
                ...prev!,
                choices: prev!.choices.map(choice =>
                    choice.choiceId === choiceId
                        ? { ...choice, ...patch }
                        : choice
                ),
            }));
            await updateChoice(storyId, storyActId, choiceId, patch);
        } catch (err) {
            setError(`Failed to update choice: ${err instanceof Error ? err.message : err}`);
            setAct(previousAct); // rollback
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

    if (loading)
        return;

    if (error)
        return <div className="alert alert-danger">{error}</div>;

    return (
        <BuildContext.Provider value={{ storyActs: storyActsList }}>
            <StoryActEditorView
                act={act}
                onUpdateAct={handleUpdateStoryAct}
                onDeleteAct={handleDeleteStoryAct}
                onAddChoice={handleAddChoice}
                onUpdateChoice={handleUpdateChoice}
                onDeleteChoice={handleDeleteChoice}
            />
        </BuildContext.Provider>
    );
};

export default StoryActEditor;