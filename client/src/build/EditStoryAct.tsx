import React, { useEffect, useState } from 'react';
import { useParams } from 'react-router-dom';
import { getStoryAct } from './BuildService.ts';
import type { StoryActFull } from '../types/build.ts';
import Loader from '../shared/Loader.tsx';
import StoryActEditorDisplay from './StoryActEditorDisplay.tsx';
import StoryDetailsList from './StoryDetailsList.tsx'; // <-- 1. IMPORTER SIDEBANE

/**
 * "Container"-komponent for EditStoryAct-siden.
 * Henter data OG håndterer 2-kolonners layout.
 */
const EditStoryAct = () => {
    const { storyId, storyActId } = useParams<{ storyId: string, storyActId: string }>();
    
    const [act, setAct] = useState<StoryActFull | null>(null);
    const [loading, setLoading] = useState<boolean>(true);
    const [error, setError] = useState<string | null>(null);

    // Datainnhenting (uendret)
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

    // --- RENDERINGS-LOGIKK ---

    if (loading) {
        return <Loader />;
    }

    if (error) {
        return <div className="container mt-4 alert alert-danger">{error}</div>;
    }

    if (!act) {
        return <div className="container mt-4">Story Act not found.</div>;
    }

    // --- 2. LEGGER TIL 2-KOLONNERS LAYOUT ---
    // (Akkurat som i din kollegas EditStory.tsx)
    return (
        <div className="container-fluid mt-4">
            <div className="row">
                <aside className="col-md-3 mb-3">
                    <StoryDetailsList 
                        storyId={Number(storyId)} 
                        activeStoryActId={Number(storyActId)} 
                    />
                </aside>
                <main className="col-md-9">
                    {/* Render display-komponenten vi lagde */}
                    <StoryActEditorDisplay act={act} />
                </main>
            </div>
        </div>
    );
};

export default EditStoryAct;