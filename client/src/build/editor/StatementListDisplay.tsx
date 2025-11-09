import React from 'react';
import type { Statement } from '../../types/build';
import { StatementDisplay } from './StatementDisplay';

interface StatementListProps {
    statements: Statement[];
}

/**
 * Maps over a list of statements and renders them.
 */
export const StatementListDisplay: React.FC<StatementListProps> = ({ statements }) => {
    return <>
        <div className="col">
            <button type="button" className="btn btn-sm btn-primary mb-1" title="Add Statement">
                <i className="bi bi-plus-lg"></i>
            </button>
        </div>
        <div className="d-grid gap-2">
            {statements && statements.length > 0 ? (
                statements.map((stmt, index) => (
                    <StatementDisplay key={stmt.id || index} statement={stmt} />
                ))
            ) : (
                <p className="fst-italic text-muted small">No statements.</p>
            )}
        </div>
    </>;
};