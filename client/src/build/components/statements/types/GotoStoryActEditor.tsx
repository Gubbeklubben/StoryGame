import type { GotoStoryAct } from '@/api';
import { Link } from 'react-router-dom';
import { useBuildContext } from '../../../BuildContext';

interface GotoStoryActEditorProps {
    statement: GotoStoryAct;
    onUpdate: (statement: GotoStoryAct) => void;
}

const GotoStoryActEditor: React.FC<GotoStoryActEditorProps> = ({ statement, onUpdate }) => {

    const { storyActs } = useBuildContext();

    const handleStoryActChange = (storyActId: number) => onUpdate({ ...statement, storyActId })
    
    return (
        <div className="col-auto">
            <div className="d-flex align-items-center gap-2">
                <select
                    className="form-select form-select-sm w-auto"
                    value={statement.storyActId}
                    onChange={e => handleStoryActChange(Number(e.target.value))}
                >
                    <option value="0">&nbsp;</option>

                    {storyActs.map(act => (
                        <option
                            key={act.storyActId}
                            value={act.storyActId}
                        >
                            {act.title}
                        </option>
                    ))}
                </select>

                <Link
                    to={`../acts/${statement.storyActId}`}
                    className={`btn btn-sm btn-outline-secondary ${statement.storyActId === 0 ? "disabled" : ""}`}
                    title="Go to chosen act"
                >
                    &rarr;
                </Link>
            </div>
        </div>
    );
};

export default GotoStoryActEditor;