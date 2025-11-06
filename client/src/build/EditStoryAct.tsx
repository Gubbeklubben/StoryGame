import React, { useEffect, useState } from 'react';
import { useParams } from 'react-router-dom';
// 1. Importerer fra .ts (og fjerner .tsx)
import { getStoryAct } from './BuildService.ts'; 
// 2. IMPORTERER DEN NYE TYPEN
import type { StoryActFull } from '../types/build.ts';
import Loader from '../shared/Loader.tsx';
import StoryActEditorDisplay from './StoryActEditorDisplay.tsx';

/**
 * "Container" component for EditStoryAct page.
 * Fetches data og handles state.
 */
const EditStoryAct = () => {
    const { storyId, storyActId } = useParams<{ storyId: string, storyActId: string }>();
    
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

    return <StoryActEditorDisplay act={act} />;
};

export default EditStoryAct;