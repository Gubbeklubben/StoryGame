import { useEffect, useState } from 'react';
import { useParams } from 'react-router-dom';
import { getStoryAct } from './BuildService';
import type { StoryActFull } from '../types';
import StoryActEditorDisplay from './StoryActEditorDisplay';

/**
 * "Container"-component for EditStoryAct page.
 * Fetches data and passes into <Outlet /> in BuildLayout.
 */
const EditStoryAct = () => {
    const params = useParams();
    const storyId = Number(params.storyId);
    const storyActId = Number(params.storyActId);

    const [act, setAct] = useState<StoryActFull | null>(null);
    const [loading, setLoading] = useState<boolean>(true);
    const [error, setError] = useState<string | null>(null);

    const fetchStoryAct = async () => {
        try {
            setLoading(true);
            const data = await getStoryAct(storyId, storyActId);
            setAct(data);
        } catch (err: any) {
            setError(`Failed to fetch story act: ${err instanceof Error ? err.message : err}`);
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchStoryAct();
    }, [storyId, storyActId]);

    if (loading)
        return;

    if (error)
        return <div className="alert alert-danger">{error}</div>;

    if (!act)
        return <div>Story Act not found.</div>;

    return (
        <StoryActEditorDisplay act={act} />
    );
};

export default EditStoryAct;