import type { GotoStoryActStatement } from "../../../types";

interface GotoStoryActProps {
    statement: GotoStoryActStatement;
}

export const GotoStoryAct: React.FC<GotoStoryActProps> = ({ statement }) => {
    return (
        <div className="col-auto">
            <div className="d-flex align-items-center gap-2">
                <select
                    className="form-select form-select-sm w-auto"
                    value={statement.targetStoryActId}
                >
                    <option value="0">&nbsp;</option>
                    {/* TODO: Need storyActs through React context or something
                    StoryActs.map((act) => (
                        <option
                            key={act.StoryActId}
                            value={act.StoryActId}
                            selected={act.StoryActId === TargetStoryActId}
                        >
                            {act.Title}
                        </option>
                    ))*/}
                </select>

                {/* TODO: Need storyId to implement this
                <a
                    href={`/Build/EditStoryAct?storyId=${StoryId}&storyActId=${TargetStoryActId}`}
                    className={`btn btn-sm btn-outline-secondary ${TargetStoryActId === 0 ? "disabled" : ""
                        }`}
                    title="Go to chosen act"
                >
                    &#8594;
                </a>*/}
            </div>
        </div>
    );
};

export default GotoStoryAct;
