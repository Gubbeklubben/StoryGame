import React from 'react';
import type { EditChoice } from '../../types/build';
import { StatementListDisplay } from './StatementListDisplay.tsx'; // Import the list from Step 3b

interface ChoiceProps {
    choice: EditChoice;
}

/**
 * Corresponds to ChoiceViewModel.cshtml (read-only)
 */
export const ChoiceDisplay: React.FC<ChoiceProps> = ({ choice }) => {
    return (
        // Corresponds to 'div.choice'
        <div className="choice border p-3 rounded d-flex flex-column gap-2 mb-3">
            <div className="d-flex justify-content-between align-items-center">
                <label className="fw-bold">Choice Text:</label>
                {/* Delete button is disabled for "read-only" */}
                <button type="button" className="btn btn-danger btn-sm" disabled>Delete Choice</button>
            </div>

            {/* Display the text in a read-only box, instead of <input> */}
            <p className="form-control bg-light">{choice.text}</p>

            {/* Corresponds to @Html.EditorFor(m => m.Statements, ...) */}
            <div className="row ms-1 gx-2">
                <div className="col-12 d-flex align-items-end mb-1">
                    <strong>Effects:</strong>
                </div>
                <div className="col-12">
                    <StatementListDisplay statements={choice.statements} />
                </div>
            </div>
        </div>
    );
};