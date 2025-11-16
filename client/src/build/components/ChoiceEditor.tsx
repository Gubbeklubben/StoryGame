import React from 'react';
import type { ChoiceDto, Statement, UpdateChoiceDto } from '@/api';
import StatementListEditor from './statements/StatementListEditor';
import type { NonNullPartial } from '@/types/utils';

interface ChoiceEditorProps {
    choice: ChoiceDto;
    onUpdate: (patch: NonNullPartial<UpdateChoiceDto>) => void;
    onDelete: () => void;
}

const ChoiceEditor: React.FC<ChoiceEditorProps> = ({ choice, onUpdate, onDelete }) => {

    const handleTextChange = (text: string) => onUpdate({ text });
    const handleStatementsChange = (statements: Statement[]) => onUpdate({statements});

    return (
        <div className="choice border p-3 rounded d-flex flex-column gap-2">
            <div className="d-grid gap-1">
                <div className="d-flex justify-content-between align-items-end">
                    <label>Choice Text</label>
                    <button type="button" className="btn btn-danger btn-sm" onClick={onDelete}>Delete Choice</button>
                </div>
                <input
                    value={choice.text}
                    onChange={e => handleTextChange(e.target.value)}
                    className="form-control"
                />
            </div>

            <div className="row ms-5 gx-2">
                <div className="col-auto d-flex align-items-center">
                    Effects:
                </div>
                <StatementListEditor
                    statements={choice.statements}
                    onUpdate={handleStatementsChange}
                />
            </div>
        </div>
    );
};

export default ChoiceEditor;