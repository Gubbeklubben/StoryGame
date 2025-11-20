import { useNavigate, Link } from 'react-router-dom';
import { useBuildContext } from '../BuildContext';
import { ErrorBanner } from '@/shared/AlertBanner';
import { useState } from 'react';

interface StoryDetailsListProps {
    storyId: number;
    activeActId?: number;
}

const StoryDetailsList = ({ storyId, activeActId }: StoryDetailsListProps) => {
    const navigate = useNavigate();
    const [error, setError] = useState<string | null>(null);

    const { acts, onAddAct, loading, error: buildContextError } = useBuildContext();

    const handleAddAct = async () => {
        setError(null);
        try {
            const act = await onAddAct({ title: `New Act ${acts.length + 1}` });
            navigate(`/build/stories/${storyId}/acts/${act.actId}`, { state: { act } });
        } catch (err) {
            console.error(err);
            setError(`Failed to add act: ${err instanceof Error ? err.message : err}`);
        }
    }

    const handleNavigateToStorySettings = () => {
        navigate(`/build/stories/${storyId}`);
    };

    const handleNavigateToAct = (actId: number) => {
        navigate(`/build/stories/${storyId}/acts/${actId}`);
    };

    return (
        <div className="d-grid gap-2">
            <div>
                <button
                    type="button"
                    className="btn btn-primary w-100"
                    onClick={handleNavigateToStorySettings}
                >
                    <i className="bi bi-gear me-2"></i>
                    Story Settings
                </button>
            </div>

            <div>
                <button
                    type="button"
                    className="btn btn-outline-info w-100"
                    onClick={handleAddAct}
                >
                    <i className="bi bi-plus-lg me-2"></i>
                    Add New Act
                </button>
            </div>

            <div>
                <Link
                    to={`/build/stories/${storyId}/validate`}
                    className="btn btn-outline-warning w-100"
                >
                    <i className="bi bi-check-circle me-2"></i>
                    Validate Story
                </Link>
            </div>

            {loading ? (
                <div>Loading acts…</div>
            ) : (error || buildContextError) ? (
                <ErrorBanner message={[error, buildContextError].filter(Boolean) as string[]} />
            ) : (
                <div>
                    {acts.length === 0 ? (
                        <div className="text-secondary">
                            No acts yet
                        </div>
                    ) : (
                        <ul className="list-group">
                            {acts.map(act => {
                                const isActive = act.actId === activeActId;
                                return (
                                    <li
                                        key={act.actId}
                                        className={`list-group-item list-group-item-action p-0 ${isActive ? 'active' : ''}`}
                                    >
                                        <button
                                            type="button"
                                            className={`d-block w-100 px-3 py-2 text-start border-0 bg-transparent
                                                ${isActive ? 'text-white' : 'text-dark'}`}
                                            onClick={() => handleNavigateToAct(act.actId)}
                                            style={{ textDecoration: 'none' }}
                                        >
                                            {act.title}
                                        </button>
                                    </li>
                                );
                            })}
                        </ul>
                    )}
                </div>
            )}
        </div>
    );
};

export default StoryDetailsList;