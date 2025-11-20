import { Link } from 'react-router-dom';
import type { ActMinimalDto, StoryFullDto, UpdateStoryDto } from "@/api";
import { SuccessBanner } from "@/shared/AlertBanner";
import useAutoResizeTextarea from '@/shared/hooks/useAutoResizeTextarea';
import type { NonNullPartial } from "@/types/utils";

interface StorySettingsEditorViewProps {
    story: StoryFullDto;
    acts: ActMinimalDto[];
    onUpdate: (patch: NonNullPartial<UpdateStoryDto>) => void;
    onDelete: () => void;
    successMessage: string;
}

const StorySettingsEditorView: React.FC<StorySettingsEditorViewProps> = ({
    story,
    acts,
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

        {successMessage && <SuccessBanner message={successMessage} />}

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
                    ref={useAutoResizeTextarea(story.description ?? '')}
                    value={story.description ?? ''}
                    onChange={e => onUpdate({ description: e.target.value })}
                    className="form-control"
                    maxLength={2000}
                />
                <div className="text-light">Max 2000 characters.</div>
            </div>
            <div>
                <label>Root Act</label>
                {acts.length === 0 ? <>
                    <div className="text-secondary">Story has no acts yet.</div>
                </> : <>
                    <select
                        className="form-select"
                        value={story.rootActId ?? 0}
                        onChange={e => onUpdate({ rootActId: Number(e.target.value) })}
                    >
                        {acts.map(
                            (act: ActMinimalDto) => (
                                <option key={act.actId} value={act.actId}>
                                    {act.title}
                                </option>
                            )
                        )}
                    </select>
                    <div className="text-light">Select the starting act for this story.</div>
                </>}
            </div>
        </div>
        
        <div className="mt-4 d-flex justify-content-center">
            <Link 
                to={`/build/stories/${story.storyId}/validate`}
                className="btn btn-outline-primary"
            >
                <i className="bi bi-check-circle me-2"></i>
                Validate Story
            </Link>
        </div>
    </>;
};

export default StorySettingsEditorView;