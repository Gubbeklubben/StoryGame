import React, { useEffect, useState } from 'react';
import { useParams } from 'react-router-dom';
import { getStoryAct } from './BuildService.ts';
import type { StoryActFull } from '../types';
import Loader from '../shared/Loader.tsx';
import StoryActEditorDisplay from './StoryActEditorDisplay.tsx';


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

    useEffect(() => {
        if (storyId && storyActId) {
            setLoading(true);
            getStoryAct(storyId, storyActId)
                .then(data => {
                    setAct(data);
                    setError(null);
                })
                .catch(err => {
                    console.error(err);
                    setError('Failed to load story act.');
                })
                .finally(() => {
                    setLoading(false);
                });
        }
    }, [storyId, storyActId]); 

    if (loading) {
        return <Loader />;
    }

    if (error) {
        return <div className="alert alert-danger">{error}</div>;
    }

    if (!act) {
        return <div>Story Act not found.</div>;
    }

    return (
        <StoryActEditorDisplay act={act} />
    );
};

export default EditStoryAct;