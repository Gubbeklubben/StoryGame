import React, { useRef } from 'react';
import type { ActFullDto, UpdateActDto, UpdateChoiceDto } from '@/api';
import ChoiceListEditor from '../components/ChoiceListEditor';
import useAutoResizeTextarea from '@/shared/hooks/useAutoResizeTextarea';

interface ActEditorViewProps {
    act: ActFullDto;
    onUpdateAct: (patch: UpdateActDto) => void;
    onDeleteAct: () => void;
    onAddChoice: () => void;
    onUpdateChoice: (choiceId: number, patch: UpdateChoiceDto) => void;
    onDeleteChoice: (choiceId: number) => void;
    onUploadImage: (file: File) => void;
}

const API_URL = import.meta.env.VITE_API_URL || '';

const ActEditorView: React.FC<ActEditorViewProps> = ({
    act,
    onUpdateAct,
    onDeleteAct,
    onAddChoice,
    onUpdateChoice,
    onDeleteChoice,
    onUploadImage,
}) => {
    
    const fileInputRef = useRef<HTMLInputElement>(null);

    const onFileChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        if (e.target.files && e.target.files.length > 0) {
            onUploadImage(e.target.files[0]);
        }
        // Reset value so the user can select the same file again if needed
        e.target.value = '';
    };

    const handleUploadClick = () => {
        fileInputRef.current?.click();
    };

    return <>
        <div className="d-flex justify-content-between align-items-center">
            <h1 className="h3">Editing Act</h1>
            <button type="button" className="btn btn-sm btn-danger" onClick={onDeleteAct}>
                Delete Act
            </button>
        </div>

        <div className="d-grid gap-3">
            <div className="p-3 border rounded d-grid gap-2">
                <div>
                    <label>Title</label>
                    <input
                        value={act.title}
                        onChange={(e) => onUpdateAct({ title: e.target.value })}
                        className="form-control"
                    />
                </div>
                <div>
                    <label>Description</label>
                    <textarea
                        ref={useAutoResizeTextarea(act.description ?? '')}
                        value={act.description ?? ''}
                        onChange={(e) => onUpdateAct({ description: e.target.value })}
                        className="form-control"
                    />
                </div>
                
                <div>
                    <label className="form-label">Act Image</label>
                        
                        <div className="d-flex flex-column gap-2">
                            {/* Hidden file input control */}
                            <input 
                                type="file" 
                                accept="image/*"
                                ref={fileInputRef}
                                style={{ display: 'none' }}
                                onChange={onFileChange}
                            />

                            {/* Custom styled button to handle user interaction for file uploads */}
                            <div>
                                <button 
                                    type="button" 
                                    className="btn btn-secondary"
                                    onClick={handleUploadClick}
                                >
                                    Upload Image
                                </button>
                            </div>

                        {/* Thumbnail of uploaded image */}
                        {act.imagePath && (
                            <div className="mt-2">
                                <img 
                                    // src={`${API_URL}/${act.imagePath}`}
                                    src={`${API_URL}/${act.imagePath?.startsWith('/') ? act.imagePath.substring(1) : act.imagePath}`}
                                    alt={act.title} 
                                    className="img-thumbnail"
                                    style={{ 
                                        maxHeight: '200px', 
                                        width: 'auto',
                                        objectFit: 'contain' 
                                    }}
                                />
                            </div>
                        )}
                    </div>
                </div>
            </div>

            <ChoiceListEditor
                act={act}
                onAddChoice={onAddChoice}
                onUpdateChoice={onUpdateChoice}
                onDeleteChoice={onDeleteChoice}
            />
        </div>
    </>;
};

export default ActEditorView;