import { useEffect, useState } from 'react';
import { useParams } from 'react-router-dom';
import { fetchStoryFull, getStoryAct } from './BuildService';
import type { StoryActFull, StoryActMinimal } from '../types';
import StoryActEditorDisplay from './StoryActEditorDisplay';
import { BuilderContext } from './BuilderContext';

/**
 * "Container"-component for EditStoryAct page.
 * Fetches data and passes into <Outlet /> in BuildLayout.
 */
const EditStoryAct = () => {
    const params = useParams();
    const storyId = Number(params.storyId);
    const storyActId = Number(params.storyActId);

    const [act, setAct] = useState<StoryActFull | null>(null);
    const [storyActsList, setStoryActsList] = useState<StoryActMinimal[]>([]);
    const [loading, setLoading] = useState<boolean>(true);
    const [error, setError] = useState<string | null>(null);

    const fetchStoryActs = async () => {
        try {
            setLoading(true);
            const [actData, storyData] = await Promise.all ([
                getStoryAct(storyId, storyActId), 
                fetchStoryFull(storyId)
            ]);
            setAct(actData);
            setStoryActsList(storyData.storyActs);
        } catch (err: any) {
            setError(`Failed to fetch story act: ${err instanceof Error ? err.message : err}`);
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchStoryActs();
    }, [storyId, storyActId]);

    if (loading)
        return;

    if (error)
        return <div className="alert alert-danger">{error}</div>;

    if (!act)
        return <div>Story Act not found.</div>;

    return (
        <BuilderContext.Provider value={{ storyActs: storyActsList }}>
            <StoryActEditorDisplay act={act} />
        </BuilderContext.Provider>
    );
};

export default EditStoryAct;