import type { AssignVariable } from '@/api';

interface AssignVariableEditorProps {
    statement: AssignVariable;
    onUpdate: (statement: AssignVariable) => void;
}

const AssignVariableEditor: React.FC<AssignVariableEditorProps> = ({ statement, onUpdate }) => {
    const variableName = statement.name;
    const variableValue = statement.value.value;

    const handleVariableNameChange = (name: string) => onUpdate({ ...statement, name });
    const handleVariableValueChange = (value: boolean) => onUpdate({ ...statement, value: { value } });

    return (
        <div className="col-auto">
            <div className="d-flex gap-2">
                <div>
                    <input
                        type="text"
                        className="form-control form-control-sm"
                        value={variableName}
                        onChange={e => handleVariableNameChange(e.target.value)}
                        placeholder="Variable name"
                    />
                </div>
                <div className="pt-1">=</div>
                <div>
                    <select
                        className="form-select form-select-sm w-auto"
                        value={String(variableValue)}
                        onChange={e => handleVariableValueChange(e.target.value === 'true')}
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
