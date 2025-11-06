import React from 'react';
import type { Statement } from '../../types/build';
import { StatementDisplay } from './StatementDisplay.tsx'; // Import the component from Step 3a

interface StatementListProps {
    statements: Statement[];
}

/**
 * Corresponds to StatementList.cshtml (read-only).
 * Maps over a list of statements and renders them.
 */
export const StatementListDisplay: React.FC<StatementListProps> = ({ statements }) => {
    return (
        <div className="d-grid gap-2 statement-list ms-4 ps-3 border-start">
            {statements && statements.length > 0 ? (
                statements.map((stmt, index) => (
                    <StatementDisplay key={stmt.id || index} statement={stmt} />
                ))
            ) : (
                <p className="fst-italic text-muted small">No statements.</p>
            )}
        </div>
    );
};