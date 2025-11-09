import type { IfElseStatement } from "../../../types";
import { StatementListDisplay } from "../StatementListDisplay";

interface IfElseProps {
    statement: IfElseStatement;
}

export const IfElse: React.FC<IfElseProps> = ({ statement }) => {
    return <>
        {/* Use grid to set up a column of labels If/Then/Else, and another column containing actual form components.
        The grid ensures the components are horizontally aligned. Note that StatementList provides its own divs. */}
        <div className="col-auto w-100 d-grid gap-2 mt-2 statement-property" style={{ gridTemplateColumns: 'auto auto 1fr' }}>
            <div className="pt-1">If</div>
            <div style={{ gridColumn: "2 / -1" }}> {/* Span till end of row */}
                <input className="form-control form-control-sm w-auto" value={String(statement.condition.value)} />
            </div>

            <div className="pt-1">Then</div>
            <StatementListDisplay statements={statement.ifBranch} />

            <div className="pt-1">Else</div>
            <StatementListDisplay statements={statement.elseBranch} />
        </div>
    </>
};

export default IfElse;