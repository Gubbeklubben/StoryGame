import { useEffect, useState } from 'react';
import { useLocation, useNavigate, useParams } from 'react-router-dom';
import { addChoice, deleteChoice, getAct, updateChoice, updateAct, uploadActImage } from '../BuildService';
import type { ActFullDto, UpdateChoiceDto, UpdateActDto } from '@/api';
import ActEditorView from './ActEditorView';
import type { NonNullPartial } from '@/types/utils';
import { useBuildContext } from '../BuildContext';
import { useDebounce } from '@/shared/hooks/useDebounce';
import { ErrorBanner } from '@/shared/AlertBanner';

const ActEditor = () => {
    const params = useParams();
    const storyId = Number(params.storyId);
    const actId = Number(params.actId);
    const navigate = useNavigate();
    const location = useLocation();
    const {onUpdateAct, onDeleteAct, error: buildContextError} = useBuildContext();

    const [act, setAct] = useState<ActFullDto | null>(null);
    const [loading, setLoading] = useState<boolean>(true);
    const [error, setError] = useState<string | null>(null);

    const fetchData = async () => {
        setLoading(true);
        setError(null);
        try {
            const data = await getAct(storyId, actId);
            setAct(data);
        } catch (err) {
            console.error(err);
            setError(`Failed to fetch act: ${err instanceof Error ? err.message : err}`);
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
    }, [storyId, actId]);

    const debouncedUpdateAct = useDebounce(async (updates: UpdateActDto) => {
        setError(null);
        try {
            await updateAct(storyId, actId, updates);
            if (updates.title)
                onUpdateAct({actId, title: updates.title})
        } catch (err) {
            console.error(err);
            setError(`Failed to update act: ${err instanceof Error ? err.message : err}`);
        }
    }, 500);

    const debouncedUpdateChoice = useDebounce(async (updates: UpdateChoiceDto, choiceId: number) => {
        setError(null);
        try {
            await updateChoice(storyId, actId, choiceId, updates);
        } catch (err) {
            console.error(err);
            setError(`Failed to update choice: ${err instanceof Error ? err.message : err}`);
        }
    }, 500);

    const handleUpdateAct = (patch: NonNullPartial<UpdateActDto>) => {
        setAct(prev => ({...prev!, ...patch}));
        debouncedUpdateAct(patch);
    };

    const handleUpdateChoice = (choiceId: number, patch: NonNullPartial<UpdateChoiceDto>) => {
        setAct(prev => ({
            ...prev!,
            choices: prev!.choices.map(choice =>
                choice.choiceId === choiceId ? { ...choice, ...patch } : choice
            ),
        }));
        debouncedUpdateChoice(patch, choiceId);
    };

    const handleImageUpload = async (file: File) => {
        if (!act) return;
        try {
            const result = await uploadActImage(storyId, actId, file);
            setAct(prev => ({ ...prev!, ...result }));
        } catch (err) {
            setError(`Failed to upload image: ${err instanceof Error ? err.message : err}`);
        }
    };

    const handleDeleteAct = async () => {
        setError(null);
        try {
            await onDeleteAct(actId);
            navigate(`/build/stories/${storyId}`, { state: { message: 'Act deleted.' } });
        } catch (err) {
            console.error(err);
            setError(`Failed to delete: ${err instanceof Error ? err.message : err}`);
        }
    };

    const handleAddChoice = async () => {
        if (!act) return;
        setError(null);
        try {
            const choice = await addChoice(storyId, actId, `Choice ${act.choices.length + 1}`);
            setAct(prev => ({ ...prev!, choices: [...prev!.choices, choice] }))
        } catch (err) {
            console.error(err);
            setError(`Failed to add choice: ${err instanceof Error ? err.message : err}`);
        }
    };

    const handleDeleteChoice = async (choiceId: number) => {
        setError(null);
        const previousAct = act;
        try {
            setAct(prev => ({
                ...prev!,
                choices: prev!.choices.filter(choice => choice.choiceId !== choiceId)
            }))
            await deleteChoice(storyId, actId, choiceId);
        } catch (err) {
            console.error(err);
            setError(`Failed to delete choice: ${err instanceof Error ? err.message : err}`);
            setAct(previousAct);
        }
    };

    if (loading) {
        return <div>Loading act…</div>;
    }

    if (!act) {
        return <div>Story Act not found.</div>;
    }

    return <>
        {(error || buildContextError) &&
            <ErrorBanner message={
                [buildContextError, error].filter(Boolean) as string[]
            } />
        }
        <ActEditorView
            act={act}
            onUpdateAct={handleUpdateAct}
            onDeleteAct={handleDeleteAct}
            onAddChoice={handleAddChoice}
            onUpdateChoice={handleUpdateChoice}
            onDeleteChoice={handleDeleteChoice}
            onUploadImage={handleImageUpload}
        />
    </>;
};

export default ActEditor;