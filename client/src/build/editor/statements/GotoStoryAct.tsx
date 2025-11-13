import type { GotoStoryActStatement } from "../../../types";
import { Link } from 'react-router-dom';
import { useBuilderContext } from '../../BuilderContext';
interface GotoStoryActProps {
    statement: GotoStoryActStatement;
}

export const GotoStoryAct: React.FC<GotoStoryActProps> = ({ statement }) => {

    const { storyActs } = useBuilderContext(); 

    return (
        <div className="col-auto">
            <div className="d-flex align-items-center gap-2">
                <select
                    className="form-select form-select-sm w-auto"
                    value={statement.storyActId}
                    onChange={() => {}} // TODO: Må implementeres for redigering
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

export default GotoStoryAct;