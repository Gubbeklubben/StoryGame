import type { StoryActMinimalDto, StoryFullDto, UpdateStoryDto } from "@/api";
import type { NonNullPartial } from "@/types/utils";

interface StorySettingsEditorViewProps {
    story: StoryFullDto;
    storyActs: StoryActMinimalDto[];
    onUpdate: (patch: NonNullPartial<UpdateStoryDto>) => void;
    onDelete: () => void;
    successMessage: string;
}

const StorySettingsEditorView: React.FC<StorySettingsEditorViewProps> = ({
    story,
    storyActs,
    onUpdate,
    onDelete,
    successMessage
}) => {
    return <>
        <div className="d-flex justify-content-between align-items-center">
            <h1 className="h3">Story Settings</h1>
            <button type="button" className="btn btn-sm btn-danger" onClick={onDelete} >
                Delete Story
            </button>
        </div>

        {successMessage && (
            <div className="alert alert-success text-center" role="alert">
                {successMessage}
            </div>
        )}

        <div className="d-grid gap-2 p-3 border rounded">
            <div>
                <label>Title</label>
                <input
                    value={story.title}
                    onChange={e => onUpdate({ title: e.target.value })}
                    className="form-control"
                    required
                />
            </div>
            <div>
                <label>Description</label>
                <textarea
                    value={story.description ?? ''}
                    onChange={e => onUpdate({ description: e.target.value })}
                    className="form-control"
                    maxLength={2000}
                />
                <div className="text-light">Max 2000 characters.</div>
            </div>
            <div>
                <label>Root Act</label>
                {storyActs.length === 0 ? (
                    <select className="form-select" disabled>
                        <option>No acts yet</option>
                    </select>
                ) : (
                    <select
                        className="form-select"
                        value={story.rootStoryActId ?? 0}
                        onChange={e => onUpdate({ rootStoryActId: Number(e.target.value) })}
                    >
                        {storyActs.map(
                            (act: StoryActMinimalDto) => (
                                <option key={act.storyActId} value={act.storyActId}>
                                    {act.title}
                                </option>
                            )
                        )}
                    </select>
                )}
                <div className="text-light">Select the starting act for this story.</div>
            </div>
        </div>
    </>;
};

export default StorySettingsEditorView;