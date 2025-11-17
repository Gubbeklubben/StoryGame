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
    onUpdate: (statement: Statement) => void;
    onDelete: () => void;
}

const StatementEditor: React.FC<StatementEditorProps> = ({ statement, onUpdate, onDelete }) => {

    const handleStatementTypeChange = (statementType: Statement['statementType']) => {
        switch (statementType) {
            case 'AssignVariable':
                onUpdate({statementType, name: '', value: {value: true}});
                break;
            case 'GotoStoryAct':
                onUpdate({statementType, storyActId: 0});
                break;
            case 'IfElse':
                onUpdate({statementType, condition: {name: ''}, ifBranch: [], elseBranch: []});
                break;
        }
    }

    const renderStatement = () => {
        if (!statement) {
            return <span className="text-danger">Invalid Statement data</span>;
        }

        console.log(statement);

        switch (statement.statementType) {
            case 'AssignVariable':
                return <AssignVariableEditor statement={statement} onUpdate={onUpdate} />;
            case 'GotoStoryAct':
                return <GotoStoryActEditor statement={statement} onUpdate={onUpdate} />;
            case 'IfElse':
                return <IfElseEditor statement={statement} onUpdate={onUpdate} />;
        }
    };

    return <>
        {/* Use Bootstrap rows and columns to fit multiple form components on the same row.
        By default, they fill the entire viewport width, but col-auto tells them to use only the space they need. */}
        <div className="row g-2">
            <div className="col-auto">
                <div className="d-flex gap-2">
                    <button
                        type="button"
                        className="btn btn-danger btn-sm"
                        title="Delete Statement"
                        onClick={onDelete}
                    >
                        <i className="bi bi-trash"></i>
                    </button>
                    <select
                        className="form-select form-select-sm w-auto"
                        value={statement.statementType}
                        onChange={e => handleStatementTypeChange(e.target.value as Statement['statementType'])}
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

export default StatementEditor;