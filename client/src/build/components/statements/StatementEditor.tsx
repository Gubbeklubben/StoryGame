import React from 'react';
import type { Statement } from '@/api';
import AssignVariableEditor from './types/AssignVariableEditor';
import GotoStoryActEditor from './types/GotoStoryActEditor';
import IfElseEditor from './types/IfElseEditor';

const statementTypes: {
    label: string;
    value: Statement['statementType'];
}[] = [
    { label: "Assign Variable", value: "AssignVariable" },
    { label: "Go to Story Act", value: "GotoStoryAct" },
    { label: "Check Variable", value: "IfElse" },
];

interface StatementEditorProps {
    statement: Statement;
}

/**
 * Uses a 'switch' to decide which partial to render.
 */
export const StatementEditor: React.FC<StatementEditorProps> = ({ statement }) => {

    const type = statement.statementType;

    const renderStatement = () => {
        if (!statement) {
            return <span className="text-danger">Invalid Statement data</span>;
        }

        console.log(statement);

        switch (type) {
            case 'AssignVariable':
                return <AssignVariableEditor statement={statement} />;
            case 'GotoStoryAct':
                return <GotoStoryActEditor statement={statement} />;
            case 'IfElse':
                return <IfElseEditor statement={statement} />;

            default:
                return <span className="text-danger">Unknown statement type</span>;
        }
    };

    return <>
        {/* Use Bootstrap rows and columns to fit multiple form components on the same row.
        By default, they fill the entire viewport width, but col-auto tells them to use only the space they need. */}
        <div className="row g-2">
            <div className="col-auto">
                <div className="d-flex gap-2">
                    <button type="button" className="btn btn-danger btn-sm" title="Delete Statement">
                        <i className="bi bi-trash"></i>
                    </button>
                    <select
                        className="form-select form-select-sm w-auto"
                        value={type}
                    >
                        {statementTypes.map((st) => (
                            <option key={st.value} value={st.value}>
                                {st.label}
                            </option>
                        ))}
                    </select>
                </div>
            </div>
            {/* Most Statement components simply continue the current row, but some (currently IfElse) explicitly start a new row. */}
            {renderStatement()}
        </div>
    </>;
};