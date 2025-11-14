import type { GotoStoryActStatement } from "../../../../types";
import { Link } from 'react-router-dom';
import { useBuildContext } from '../../../BuildContext';

interface GotoStoryActEditorProps {
    statement: GotoStoryActStatement;
}

export const GotoStoryActEditor: React.FC<GotoStoryActEditorProps> = ({ statement }) => {

    const { storyActs } = useBuildContext();

    return (
        <div className="col-auto">
            <div className="d-flex align-items-center gap-2">
                <select
                    className="form-select form-select-sm w-auto"
                    value={statement.storyActId}
                    onChange={() => { }} // TODO: Må implementeres for redigering
                >
                    <option value="0">&nbsp;</option>

                    {storyActs.map((act) => (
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
                    &#8594;
                </Link>
            </div>
        </div>
    );
};

export default GotoStoryActEditor;