import { useEffect, useState } from 'react';
import { useParams } from 'react-router-dom';
import { fetchStoryFull, getStoryAct } from '../BuildService';
import type { StoryActFullDto, StoryActMinimalDto } from '@/api';
import StoryActEditorView from './StoryActEditorView';
import { BuildContext } from '../BuildContext';

/**
 * "Container"-component for EditStoryAct page.
 * Fetches data and passes into <Outlet /> in BuildLayout.
 */
const StoryActEditor = () => {
    const params = useParams();
    const storyId = Number(params.storyId);
    const storyActId = Number(params.storyActId);

    const [act, setAct] = useState<StoryActFullDto | null>(null);
    const [storyActsList, setStoryActsList] = useState<StoryActMinimalDto[]>([]);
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
        <BuildContext.Provider value={{ storyActs: storyActsList }}>
            <StoryActEditorView act={act} />
        </BuildContext.Provider>
    );
};

export default StoryActEditor;