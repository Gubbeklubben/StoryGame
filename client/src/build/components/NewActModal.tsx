import React, { useState, useEffect } from 'react';
import { createPortal } from 'react-dom';
import type { CreateActDto } from '@/api';

interface NewActModalProps {
    show: boolean;
    onClose: () => void;
    onCreateAct: (act: CreateActDto) => Promise<void>;
}

const NewActModal: React.FC<NewActModalProps> = ({ show, onClose, onCreateAct }) => {
    const [title, setTitle] = useState('');
    const [description, setDescription] = useState('');
    const [creating, setCreating] = useState(false);
    const [error, setError] = useState<string | null>(null);

    // Reset form when modal closes
    useEffect(() => {
        if (!show) {
            setTitle('');
            setDescription('');
            setError(null);
        }
    }, [show]);

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        
        if (!title.trim()) {
            setError('Act title is required');
            return;
        }

        setCreating(true);
        setError(null);

        try {
            await onCreateAct({
                title: title.trim(),
                description: description.trim() || undefined
            });
            onClose();
        } catch (err) {
            console.error(err);
            setError(`Failed to create act: ${err instanceof Error ? err.message : err}`);
        } finally {
            setCreating(false);
        }
    };

    if (!show) return null;

    return createPortal(
        <>
            {/* Bootstrap Modal Backdrop */}
            <div 
                className="modal-backdrop fade show" 
                onClick={onClose}
            />
            
            {/* Bootstrap Modal */}
            <div 
                className="modal fade show" 
                style={{ display: 'block' }}
                tabIndex={-1}
                role="dialog"
            >
                <div className="modal-dialog" role="document">
                    <div className="modal-content">
                        <div className="modal-header">
                            <h5 className="modal-title">Create New Act</h5>
                            <button
                                type="button"
                                className="btn-close"
                                onClick={onClose}
                                disabled={creating}
                                aria-label="Close"
                            />
                        </div>
                        
                        <form onSubmit={handleSubmit}>
                            <div className="modal-body">
                                {error && (
                                    <div className="alert alert-danger" role="alert">
                                        {error}
                                    </div>
                                )}
                                
                                <div className="mb-3">
                                    <label htmlFor="actTitle" className="form-label">
                                        Title <span className="text-danger">*</span>
                                    </label>
                                    <input
                                        type="text"
                                        className="form-control"
                                        id="actTitle"
                                        value={title}
                                        onChange={e => setTitle(e.target.value)}
                                        maxLength={100}
                                        required
                                        autoFocus
                                        disabled={creating}
                                    />
                                    <div className="form-text">
                                        Max 100 characters
                                    </div>
                                </div>
                                
                                <div className="mb-3">
                                    <label htmlFor="actDescription" className="form-label">
                                        Description <span className="text-muted">(optional)</span>
                                    </label>
                                    <textarea
                                        className="form-control"
                                        id="actDescription"
                                        value={description}
                                        onChange={e => setDescription(e.target.value)}
                                        maxLength={2000}
                                        rows={3}
                                        disabled={creating}
                                    />
                                    <div className="form-text">
                                        Max 2000 characters
                                    </div>
                                </div>
                            </div>
                            
                            <div className="modal-footer">
                                <button
                                    type="button"
                                    className="btn btn-secondary"
                                    onClick={onClose}
                                    disabled={creating}
                                >
                                    Cancel
                                </button>
                                <button
                                    type="submit"
                                    className="btn btn-primary"
                                    disabled={creating || !title.trim()}
                                >
                                    {creating ? 'Creating...' : 'Create Act'}
                                </button>
                            </div>
                        </form>
                    </div>
                </div>
            </div>
        </>,
        document.body
    );
};

export default NewActModal;
