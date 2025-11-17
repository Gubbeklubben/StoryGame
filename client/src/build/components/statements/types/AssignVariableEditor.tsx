import type { AssignVariableStatement } from '../../../../types';

interface AssignVariableEditorProps {
    statement: AssignVariableStatement;
}

const AssignVariableEditor: React.FC<AssignVariableEditorProps> = ({ statement }) => {
    const variableName = statement.name;
    const variableValue = statement.value.value;

    return (
        <div className="col-auto">
            <div className="d-flex gap-2">
                <div>
                    <input
                        type="text"
                        className="form-control form-control-sm"
                        value={variableName}
                        placeholder="Variable name"
                    />
                </div>
                <div className="pt-1">=</div>
                <div>
                    <select
                        className="form-select form-select-sm w-auto"
                        value={String(variableValue)}
                    >
                        <option value="true">True</option>
                        <option value="false">False</option>
                    </select>
                </div>
            </div>
        </div>
    );
};

export default AssignVariableEditor;
