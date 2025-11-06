import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { apiFetch } from '../utils/apiFetch';
import type { StoryFull, StoryActMinimal } from '../types';

const API_URL = import.meta.env.VITE_API_URL || '';

interface StoryDetailsListProps {
    storyId: number;
    activeStoryActId?: number | null;
}

const StoryDetailsList = ({ storyId, activeStoryActId }: StoryDetailsListProps) => {
    const [storyActs, setStoryActs] = useState<StoryActMinimal[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const navigate = useNavigate();

    const fetchStoryActs = async () => {
        try {
            setLoading(true);
            setError(null);
            const data = await apiFetch<StoryFull>(
                `${API_URL}/api/stories/${storyId}`,
                { method: 'GET' }
            );
            setStoryActs(data.storyActs);
        } catch (err) {
            console.error('Failed to fetch story acts:', err);
            setError(err instanceof Error ? err.message : 'Failed to load story acts');
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchStoryActs();
    }, [storyId]);

    const handleAddStoryAct = async () => {
        try {
            const response = await apiFetch<StoryActMinimal>(
                `${API_URL}/api/stories/${storyId}/story-acts`,
                {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({ title: 'New Act', description: '' })
                }
            );
            // Refresh the list after adding
            await fetchStoryActs();
            // Navigate to the newly created act
            navigate(`/build/stories/${storyId}/acts/${response.storyActId}`);
        } catch (err) {
            console.error('Failed to create story act:', err);
            setError(err instanceof Error ? err.message : 'Failed to create story act');
        }
    };

    const handleNavigateToStorySettings = () => {
        navigate(`/build/stories/${storyId}`);
    };

    const handleNavigateToStoryAct = (storyActId: number) => {
        navigate(`/build/stories/${storyId}/acts/${storyActId}`);
    };

    if (loading) {
        return (
            <div className="d-grid gap-2">
                <div className="text-center text-muted">Loading...</div>
            </div>
        );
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
                                        className={`d-block w-100 px-3 py-2 text-start border-0 bg-transparent ${
                                            isActive ? 'text-white' : 'text-dark'
                                        }`}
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
