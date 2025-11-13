import type { GotoStoryActStatement } from "../../../types";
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
                    value={statement.targetStoryActId}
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

                {/* TODO: Need storyId to implement this
                <a
                    href={`/Build/EditStoryAct?storyId=${StoryId}&storyActId=${TargetStoryActId}`}
                    ...
                >
                    &#8594;
                </a>*/}
            </div>
        </div>
    );
};

export default GotoStoryAct;