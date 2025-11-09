import React from 'react';
import type { StoryActFull } from '../types/build.ts';
// Importerer de gjenbrukbare "partial"-komponentene
import { ChoiceDisplay } from './editor/ChoiceDisplay.tsx';
import { StatementListDisplay } from './editor/StatementListDisplay.tsx';

interface DisplayProps {
    act: StoryActFull;
}

/**
 * Corresponds to EditStoryAct.cshtml (read-only).
 * Shows all story act data.
 */
const StoryActEditorDisplay: React.FC<DisplayProps> = ({ act }) => {
    return (
        <div>
            <div className="d-flex gap-3 mb-3">
                <h1 className="h3">Editing: {act.title}</h1>
                
                <button type="button" className="btn btn-sm btn-danger" disabled>
                    Delete Act
                </button>
            </div>

            <div className="d-grid gap-3">
                <div>
                    <h4>Story Act Info</h4>
                    <div className="p-3 border rounded">
                        <div className="mb-2">
                            <label className="fw-bold">Title:</label>
                            <p className="form-control bg-light">{act.title}</p>
                        </div>
                        <div className="mb-2">
                            <label className="fw-bold">Description:</label>
                            <p className="form-control bg-light" style={{ minHeight: '100px' }}>
                                {act.description}
                            </p>
                        </div>
                        {act.imagePath && (
                            <div>
                                <label className="fw-bold">Image:</label>
                                <img 
                                    src={`/${act.imagePath}`} 
                                    alt={act.title} 
                                    className="img-fluid rounded mt-2" 
                                />
                            </div>
                        )}
                    </div>
                </div>

                <div>
                    <h4>Choices</h4>
                    <div id="choices-container" className="d-flex flex-column gap-2">
                        {act.choices && act.choices.length > 0 ? (
                            act.choices.map((choice) => (
                                <ChoiceDisplay key={choice.choiceId} choice={choice} />
                            ))
                        ) : (
                            <p className="fst-italic">No choices for this act (this is an ending).</p>
                        )}
                    </div>
                    <button type="button" className="btn btn-primary mt-2" disabled>
                        Add New Choice
                    </button>
                </div>
            </div>
        </div>
    );
};

export default StoryActEditorDisplay;