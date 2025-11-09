import React from 'react';
import type { Statement } from '../../types/build';
import AssignVariable from './statements/AssignVariable';
import GotoStoryAct from './statements/GotoStoryAct';
import IfElse from './statements/IfElse';

const statementTypes = [
    { label: "", value: "" },
    { label: "Assign Variable", value: "assign_variable" },
    { label: "Go to Story Act", value: "goto_story_act" },
    { label: "Check Variable", value: "if_else" },
];

interface StatementProps {
    statement: Statement;
}

/**
 * Uses a 'switch' to decide which partial to render.
 */
export const StatementDisplay: React.FC<StatementProps> = ({ statement }) => {

    const type = statement.stmt_type;

    const renderStatement = () => {
        if (!statement) {
            return <span className="text-danger">Invalid Statement data</span>;
        }

        console.log(statement);

        switch (type) {
            case 'assign_variable':
                return <AssignVariable statement={statement} />;
            case 'goto_story_act':
                return <GotoStoryAct statement={statement} />;
            case 'if_else':
                return <IfElse statement={statement} />;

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