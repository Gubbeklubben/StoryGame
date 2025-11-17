import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import type { StoryActMinimalDto } from '@/api';
import { addStoryAct, getStory } from '../BuildService';

interface StoryDetailsListProps {
    storyId: number;
    activeStoryActId?: number;
}

const StoryDetailsList = ({ storyId, activeStoryActId }: StoryDetailsListProps) => {
    const [storyActs, setStoryActs] = useState<StoryActMinimalDto[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const navigate = useNavigate();

    const fetchStoryActs = async () => {
        setLoading(true);
        setError(null);
        try {
            const data = await getStory(storyId);
            setStoryActs(data.storyActs);
        } catch (err) {
            console.error('Failed to get story acts:', err);
            setError(`Failed to get story acts: ${err instanceof Error ? err.message : err}`);
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchStoryActs();
    }, [storyId]);

    const handleAddStoryAct = async () => {
        try {
            const newAct = await addStoryAct(storyId, { title: `New Act ${storyActs.length + 1}` });
            // Add the new act to the end of the list
            setStoryActs([...storyActs, newAct]);
            // Navigate to the newly created act
            navigate(`/build/stories/${storyId}/acts/${newAct.storyActId}`);
        } catch (err) {
            console.error('Failed to create story act:', err);
            setError(`Failed to create story act: ${err instanceof Error ? err.message : err}`);
        }
    };

    const handleNavigateToStorySettings = () => {
        navigate(`/build/stories/${storyId}`);
    };

    const handleNavigateToStoryAct = (storyActId: number) => {
        navigate(`/build/stories/${storyId}/acts/${storyActId}`);
    };

    if (loading) {
        return null; // handled by global loader component triggered by apiFetch
    }

    if (error) {
        return (
            <div className="d-grid gap-2">
                <div className="alert alert-danger" role="alert">
                    {error}
                </div>
            </div>
        );
    }

    return (
        <div className="d-grid gap-2">
            <div>
                <button
                    type="button"
                    className="btn btn-primary w-100"
                    onClick={handleNavigateToStorySettings}
                >
                    Story Settings
                </button>
            </div>

            <div>
                <button
                    type="button"
                    className="btn btn-primary w-100"
                    onClick={handleAddStoryAct}
                >
                    Add New Act
                </button>
            </div>

            <div>
                <ul className="list-group">
                    {storyActs.length === 0 ? (
                        <li className="list-group-item text-muted text-center">
                            No acts yet
                        </li>
                    ) : (
                        storyActs.map((act) => {
                            const isActive = act.storyActId === activeStoryActId;
                            return (
                                <li
                                    key={act.storyActId}
                                    className={`list-group-item p-0 ${isActive ? 'active' : ''}`}
                                >
                                    <button
                                        type="button"
                                        className={`d-block w-100 px-3 py-2 text-start border-0 bg-transparent
                                            ${isActive ? 'text-white' : 'text-dark'}`}
                                        onClick={() => handleNavigateToStoryAct(act.storyActId)}
                                        style={{ textDecoration: 'none' }}
                                    >
                                        {act.title}
                                    </button>
                                </li>
                            );
                        })
                    )}
                </ul>
            </div>
        </div>
    );
};

export default StoryDetailsList;