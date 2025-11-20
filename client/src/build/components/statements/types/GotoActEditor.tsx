import type { GotoAct } from '@/api';
import { Link } from 'react-router-dom';
import { useBuildContext } from '../../../BuildContext';

interface GotoActEditorProps {
    statement: GotoAct;
    onUpdate: (statement: GotoAct) => void;
}

const GotoActEditor: React.FC<GotoActEditorProps> = ({ statement, onUpdate }) => {

    const { acts } = useBuildContext();

    const handleActChange = (actId: number) => onUpdate({ ...statement, actId })
    
    return (
        <div className="col-auto">
            <div className="d-flex align-items-center gap-2">
                <select
                    className="form-select form-select-sm w-auto"
                    value={statement.actId}
                    onChange={e => handleActChange(Number(e.target.value))}
                >
                    <option value="0">&nbsp;</option>

                    {acts.map(act => (
                        <option
                            key={act.actId}
                            value={act.actId}
                        >
                            {act.title}
                        </option>
                    ))}
                </select>

                <Link
                    to={`../acts/${statement.actId}`}
                    className={`btn btn-sm btn-outline-secondary ${statement.actId === 0 ? "disabled" : ""}`}
                    title="Go to chosen act"
                >
                    &rarr;
                </Link>
            </div>
        </div>
    );
};

export default GotoActEditor;