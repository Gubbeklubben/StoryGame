import React from 'react';
import type { StoryActFullDto } from '@/api';
import { ChoiceEditor } from '../components/ChoiceEditor';

interface StoryActEditorViewProps {
    act: StoryActFullDto;
}

const StoryActEditorView: React.FC<StoryActEditorViewProps> = ({ act }) => {
    return <>
        <h1 className="h3">Editing Story Act</h1>

        <div className="d-grid gap-3">
            <div className="p-3 border rounded d-grid gap-2">
                <div>
                    <label>Title</label>
                    <input
                        value={act.title}
                        className="form-control"
                    />
                </div>
                <div>
                    <label>Description</label>
                    <textarea
                        value={act.description ?? ''}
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

            <div>
                <h4>Choices</h4>
                <div id="choices-container" className="d-flex flex-column gap-2">
                    {act.choices && act.choices.length > 0 ? (
                        act.choices.map((choice, index) => (
                            <ChoiceEditor key={choice.choiceId} choice={choice} index={index} />
                        ))
                    ) : (
                        <p className="fst-italic">No choices for this act (this is an ending).</p>
                    )}
                </div>
            </div>

            <div className="d-flex gap-2">
                <button type="button" className="btn btn-primary">
                    Add New Choice
                </button>
                <button type="button" className="btn btn-danger">
                    Delete Act
                </button>
            </div>
        </div>
    </>;
};

export default StoryActEditorView;