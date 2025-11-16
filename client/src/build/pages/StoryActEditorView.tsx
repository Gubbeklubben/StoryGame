import React from 'react';
import type { StoryActFullDto, UpdateStoryActDto, UpdateChoiceDto } from '@/api';
import type { NonNullPartial } from '@/types/utils';
import ChoiceListEditor from '../components/ChoiceListEditor';

interface StoryActEditorViewProps {
    act: StoryActFullDto;
    onUpdateAct: (patch: NonNullPartial<UpdateStoryActDto>) => void;
    onDeleteAct: () => void;
    onAddChoice: () => void;
    onUpdateChoice: (choiceId: number, patch: NonNullPartial<UpdateChoiceDto>) => void;
    onDeleteChoice: (choiceId: number) => void;
}

const StoryActEditorView: React.FC<StoryActEditorViewProps> = ({
    act,
    onUpdateAct,
    onDeleteAct,
    onAddChoice,
    onUpdateChoice,
    onDeleteChoice,
}) => {
    return <>
        <div className="d-flex justify-content-between align-items-center">
            <h1 className="h3">Editing Act</h1>
            <button type="button" className="btn btn-sm btn-danger" onClick={onDeleteAct}>
                Delete Act
            </button>
        </div>

        <div className="d-grid gap-3">
            <div className="p-3 border rounded d-grid gap-2">
                <div>
                    <label>Title</label>
                    <input
                        value={act.title}
                        onChange={(e) => onUpdateAct({ title: e.target.value })}
                        className="form-control"
                    />
                </div>
                <div>
                    <label>Description</label>
                    <textarea
                        value={act.description ?? ''}
                        onChange={(e) => onUpdateAct({ description: e.target.value })}
                        className="form-control"
                    />
                </div>
                {/* TODO: Show a thumbnail instead of filling the entire screen*/}
                {/*act.imagePath && (
                    <div>
                        <label className="fw-bold">Image:</label>
                        <img 
                            src={`/${act.imagePath}`} 
                            alt={act.title} 
                            className="img-fluid rounded mt-2" 
                        />
                    </div>
                )*/}
            </div>

            <ChoiceListEditor
                act={act}
                onAddChoice={onAddChoice}
                onUpdateChoice={onUpdateChoice}
                onDeleteChoice={onDeleteChoice}
            />
        </div>
    </>;
};

export default StoryActEditorView;