import { useNavigate } from 'react-router-dom';
import { useBuildContext } from '../BuildContext';

interface StoryDetailsListProps {
    storyId: number;
    activeStoryActId?: number;
}

const StoryDetailsList = ({ storyId, activeStoryActId }: StoryDetailsListProps) => {
    const navigate = useNavigate();

    const { storyActs, onAddStoryAct } = useBuildContext();

    const handleAddStoryAct = async () => {
        const act = await onAddStoryAct({ title: `New Act ${storyActs.length + 1}` });
        navigate(`/build/stories/${storyId}/acts/${act.storyActId}`, { state: { act } });
    }

    const handleNavigateToStorySettings = () => {
        navigate(`/build/stories/${storyId}`);
    };

    const handleNavigateToStoryAct = (storyActId: number) => {
        navigate(`/build/stories/${storyId}/acts/${storyActId}`);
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