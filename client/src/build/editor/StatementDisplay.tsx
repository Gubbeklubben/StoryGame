import React from 'react';
// Importerer de eksisterende typene fra build.ts
import type { Statement, AssignVariableStatement, GotoStoryActStatement, IfElseStatement } from '../../types/build';
// Importerer StatementListDisplay (som vi lager i neste fil) for rekursjon
import { StatementListDisplay } from './StatementListDisplay.tsx'; 

interface StatementProps {
    statement: Statement;
}

// --- Interne komponenter for hver statement-type ---
// (Disse er uendret)

const AssignVariable: React.FC<{ s: AssignVariableStatement }> = ({ s }) => (
    <span>
        SET <strong>{s.variableName}</strong> = <strong>{s.variableValue}</strong>
    </span>
);

const GotoStoryAct: React.FC<{ s: GotoStoryActStatement }> = ({ s }) => (
    <span>
        GOTO Act (ID: <strong>{s.targetStoryActId}</strong>)
    </span>
);

const IfElse: React.FC<{ s: IfElseStatement }> = ({ s }) => (
    <div className="w-100 d-grid gap-2">
        <div>
            IF ( <strong>{s.conditionVariable}</strong> )
        </div>
        <div className="ps-2">
            <div className="text-muted small">THEN:</div>
            <StatementListDisplay statements={s.ifBranch} />
        </div>
        <div className="ps-2">
            <div className="text-muted small">ELSE:</div>
            <StatementListDisplay statements={s.elseBranch} />
        </div>
    </div>
);

/**
 * Corresponds to StatementViewModel.cshtml (read-only).
 * Uses a 'switch' to decide which partial to render.
 */
export const StatementDisplay: React.FC<StatementProps> = ({ statement }) => {
    
    const renderStatement = () => {
        if (!statement) {
            return <span className="text-danger">Invalid Statement data</span>;
        }

        switch (statement.type) {
            case 'AssignVariable':
                return <AssignVariable s={statement as AssignVariableStatement} />;
            case 'GotoStoryAct':
                return <GotoStoryAct s={statement as GotoStoryActStatement} />;
            case 'IfElse':
                return <IfElse s={statement as IfElseStatement} />;
            
            default:
                return <span className="text-danger">Unknown statement type</span>;
        }
    };

    return (
        <div className="row g-2 statement alert alert-light p-2">
            <div className="col-auto">
                {/* Denne linjen er OK, fordi 'statement' her er fortsatt den fulle 'Statement'-unionen */}
                <span className="badge bg-primary me-2">{statement ? statement.type : '...'}</span>
            </div>
            <div className="col-auto">
                {renderStatement()}
            </div>
        </div>
    );
};