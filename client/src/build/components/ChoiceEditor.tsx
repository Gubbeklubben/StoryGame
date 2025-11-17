import React from 'react';
import type { EditChoice } from '../../types/build';
import { StatementListEditor } from './statements/StatementListEditor';

interface ChoiceEditorProps {
    choice: EditChoice;
    index: number;
}

export const ChoiceEditor: React.FC<ChoiceEditorProps> = ({ choice, index }) => {
    return (
        <div className="choice border p-3 rounded d-flex flex-column gap-2">
            <div className="d-grid gap-1">
                <div className="d-flex justify-content-between align-items-center">
                    <label>Choice {index + 1}</label>
                    <button type="button" className="btn btn-danger btn-sm">Delete Choice</button>
                </div>
                <input
                    value={choice.text}
                    className="form-control"
                />
            </div>

            <div className="row ms-5 gx-2">
                <div className="col-auto d-flex align-items-end">
                    Effects:
                </div>
                <StatementListEditor statements={choice.statements} />
            </div>
        </div>
    );
};