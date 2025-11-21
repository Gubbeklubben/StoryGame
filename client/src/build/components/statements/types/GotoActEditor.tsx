import { useState, useCallback } from 'react';
import type { GotoAct, CreateActDto } from '@/api';
import { Link } from 'react-router-dom';
import { useBuildContext } from '../../../BuildContext';
import { ErrorBanner } from '@/shared/AlertBanner';
import NewActModal from '../../NewActModal';

interface GotoActEditorProps {
    statement: GotoAct;
    onUpdate: (statement: GotoAct) => void;
}

const GotoActEditor: React.FC<GotoActEditorProps> = ({ statement, onUpdate }) => {

    const { acts, onAddAct, loading, error } = useBuildContext();
    const [showModal, setShowModal] = useState(false);

    const handleActChange = useCallback((e: React.ChangeEvent<HTMLSelectElement>) => {
        const value = e.target.value;
        
        // Check if user selected the "Create new act" option
        if (value === 'CREATE_NEW') {
            setShowModal(true);
            return;
        }
        
        onUpdate({ ...statement, actId: Number(value) });
    }, [statement, onUpdate]);

    const handleCreateAct = useCallback(async (actData: CreateActDto) => {
        const newAct = await onAddAct(actData);
        // Auto-select the newly created act
        onUpdate({ ...statement, actId: newAct.actId });
    }, [onAddAct, onUpdate, statement]);

    const handleCloseModal = useCallback(() => setShowModal(false), []);
    const handleOpenModal = useCallback(() => setShowModal(true), []);

    if (loading) {
        return <div>Loading acts…</div>;
    }

    if (error) {
        return <ErrorBanner message={error} />;
    }
    
    return (
        <div className="col-auto">
            <NewActModal
                show={showModal}
                onClose={handleCloseModal}
                onCreateAct={handleCreateAct}
            />
            
            <div className="d-flex align-items-center gap-2">
                <select
                    className="form-select form-select-sm w-auto"
                    value={statement.actId}
                    onChange={handleActChange}
                >
                    <option 
                        value="CREATE_NEW" 
                        style={{ fontStyle: 'italic', color: '#6c757d' }}
                    >
                        + New Act
                    </option>
                    <option disabled>────────────</option>
                    <option value="0">&nbsp;</option>

                    {acts.map(act => (
                        <option
                            key={act.actId}
                            value={act.actId}
                        >
                            {act.title}
                        </option>
                    ))}
                </select>

                <button
                    type="button"
                    className="btn btn-sm btn-outline-primary"
                    onClick={handleOpenModal}
                    title="Create new act"
                >
                    +
                </button>

                <Link
                    to={`../acts/${statement.actId}`}
                    className={`btn btn-sm btn-outline-secondary ${statement.actId === 0 ? "disabled" : ""}`}
                    title="Go to chosen act"
                >
                    &rarr;
                </Link>
            </div>
        </div>
    );
};

export default GotoActEditor;