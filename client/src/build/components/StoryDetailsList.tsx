import { useNavigate } from 'react-router-dom';
import { useBuildContext } from '../BuildContext';

interface StoryDetailsListProps {
    storyId: number;
    activeActId?: number;
}

const StoryDetailsList = ({ storyId, activeActId }: StoryDetailsListProps) => {
    const navigate = useNavigate();

    const { acts, onAddAct } = useBuildContext();

    const handleAddAct = async () => {
        const act = await onAddAct({ title: `New Act ${acts.length + 1}` });
        navigate(`/build/stories/${storyId}/acts/${act.actId}`, { state: { act } });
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
                    Story Settings
                </button>
            </div>

            <div>
                <button
                    type="button"
                    className="btn btn-primary w-100"
                    onClick={handleAddAct}
                >
                    Add New Act
                </button>
            </div>

            <div>
                <ul className="list-group">
                    {acts.length === 0 ? (
                        <li className="list-group-item text-muted text-center">
                            No acts yet
                        </li>
                    ) : (
                        acts.map((act) => {
                            const isActive = act.actId === activeActId;
                            return (
                                <li
                                    key={act.actId}
                                    className={`list-group-item p-0 ${isActive ? 'active' : ''}`}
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
                        })
                    )}
                </ul>
            </div>
        </div>
    );
};

export default StoryDetailsList;