import React from 'react';
import type { Statement } from '@/api';
import StatementEditor from './StatementEditor';

interface StatementListEditorProps {
    statements: Statement[];
    onUpdate: (statements: Statement[]) => void;
}

/**
 * Maps over a list of statements and renders them.
 */
const StatementListEditor: React.FC<StatementListEditorProps> = ({ statements, onUpdate }) => {

    // Add statement: Return the current list of statements with a new one added at the end.
    const handleAddStatement = () => {
        onUpdate([
            ...statements,
            {
                statementType: 'GotoStoryAct',
                storyActId: 0
            }
        ]);
    }

    // Update statement: Return the current list of statements where the given index is replaced with a new statement.
    const handleUpdateStatement = (indexToReplace: number, newStatement: Statement) => {
        onUpdate(
            statements.map(
                (oldStatement, index) =>
                    index === indexToReplace
                    ? newStatement
                    : oldStatement
            )
        )
    }

    // Delete statement: Return the current list of statements where the given index is filtered out.
    const handleDeleteStatement = (indexToDelete: number) => {
        onUpdate(
            statements.filter(
                (_, index) => index !== indexToDelete
            )
        )
    }

    return <>
        <div className="col">
            <button
                type="button"
                className="btn btn-sm btn-primary mb-1"
                title="Add Statement"
                onClick={handleAddStatement}
            >
                <i className="bi bi-plus-lg"></i>
            </button>
        </div>
        <div className="d-grid gap-2">
            {statements && statements.length > 0 ? (
                statements.map((statement, index) => (
                    <StatementEditor
                        key={index}
                        statement={statement}
                        onUpdate={(statement) => handleUpdateStatement(index, statement)}
                        onDelete={() => handleDeleteStatement(index)}
                    />
                ))
            ) : (
                <div className="text-light small mt-1"><div>No effect.</div></div>
            )}
        </div>
    </>;
};

export default StatementListEditor;